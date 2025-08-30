using System.Diagnostics;

namespace RecipePlanning.Services.Services;

public class ImportService(IRecipePlanningDbContext context, ILogger<ImportService> logger) : IImportService
{
    public async Task<ImportResultDto> ImportXmlAsync(Stream xmlStream)
    {
        ImportResultDto result = new()
        {
            Success = true,
            Message = "Импорт завершен успешно",
            Errors = [],
        };

        Stopwatch stopwatch = Stopwatch.StartNew();

        try
        {
            XDocument doc = XDocument.Load(xmlStream);
            List<XElement> records = doc.Descendants("RECORD").ToList();

            result.ProcessedCount = records.Count;

            foreach (XElement record in records)
            {
                try
                {
                    await ProcessRecordAsync(record, result);
                }
                catch (Exception ex)
                {
                    int rowNumber = records.IndexOf(record) + 1;
                    result.Errors.Add(new ImportErrorDto
                    {
                        RowNumber = rowNumber,
                        ErrorType = "ProcessingError",
                        Message = ex.Message,
                    });
                    result.SkippedCount++;
                }
            }

            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при импорте XML");
            result.Success = false;
            result.Message = $"Ошибка импорта: {ex.Message}";
        }

        stopwatch.Stop();
        result.ExecutionTime = stopwatch.Elapsed;

        return result;
    }

    /// <inheritdoc />
    public async Task<ImportResultDto> ValidateXmlAsync(Stream xmlStream)
    {
        ImportResultDto result = new()
        {
            Success = true,
            Message = "Валидация завершена успешно",
            Errors = [],
        };

        try
        {
            XDocument doc = await XDocument.LoadAsync(xmlStream, LoadOptions.None, CancellationToken.None);
            List<XElement> records = doc.Descendants("RECORD").ToList();

            result.ProcessedCount = records.Count;

            foreach (XElement record in records)
            {
                try
                {
                    ValidateRecord(record);
                }
                catch (Exception ex)
                {
                    int rowNumber = records.IndexOf(record) + 1;
                    result.Errors.Add(new ImportErrorDto
                    {
                        RowNumber = rowNumber,
                        ErrorType = "ValidationError",
                        Message = ex.Message,
                    });
                }
            }

            if (result.Errors.Count != 0)
            {
                result.Success = false;
                result.Message = $"Найдено {result.Errors.Count} ошибок валидации";
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при валидации XML");
            result.Success = false;
            result.Message = $"Ошибка валидации: {ex.Message}";
        }

        return result;
    }

    /// <summary>
    ///     Получить статистику импорта
    /// </summary>
    public async Task<ImportStatisticsDto> GetImportStatisticsAsync()
    {
        ImportStatisticsDto stats = new();

        try
        {
            stats.UniquePatients = await context.Patients.CountAsync();
            stats.UniqueMedications = await context.Medications.CountAsync();
            stats.UniqueDoctors = await context.Doctors.CountAsync();
            stats.UniquePrivileges = await context.Privileges.CountAsync();
            stats.ActivePrescriptions = await context.Prescriptions
               .Where(p => !p.IsRevoked && !p.IsDeleted)
               .CountAsync();
            stats.RealisedPrescriptions = await context.Prescriptions
               .Where(p => p.IsRealised && !p.IsRevoked && !p.IsDeleted)
               .CountAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при получении статистики импорта");
        }

        return stats;
    }

    private async Task ProcessRecordAsync(XElement record, ImportResultDto result)
    {
        // Проверяем, что рецепт не отозван
        bool isRevoked = GetBooleanValue(record, "IS_REVOKED");
        bool isDeleted = GetBooleanValue(record, "IS_DELETE");

        if (isRevoked || isDeleted)
        {
            result.SkippedCount++;

            return;
        }

        // Получаем или создаем пациента
        string patientFullName = GetStringValue(record, "PAT_FIO");
        string patientCardNumber = GetStringValue(record, "PAT_CARD");

        if (string.IsNullOrWhiteSpace(patientFullName) || string.IsNullOrWhiteSpace(patientCardNumber))
        {
            throw new InvalidOperationException("Отсутствуют обязательные данные пациента");
        }

        Patient patient = await GetOrCreatePatientAsync(patientFullName, patientCardNumber);

        // Получаем или создаем препарат
        string medicationName = GetStringValue(record, "MED_NAME");
        string medicationDose = GetStringValue(record, "MED_DOSE");
        string medicationDosageForm = GetStringValue(record, "MED_DOSAGE_FORM");

        if (string.IsNullOrWhiteSpace(medicationName))
        {
            throw new InvalidOperationException("Отсутствует название препарата");
        }

        Medication medication = await GetOrCreateMedicationAsync(medicationName, medicationDose, medicationDosageForm);

        // Получаем или создаем врача
        string doctorFullName = GetStringValue(record, "DOC_FIO");
        Doctor? doctor = null;
        if (!string.IsNullOrWhiteSpace(doctorFullName))
        {
            doctor = await GetOrCreateDoctorAsync(doctorFullName);
        }

        // Получаем или создаем льготу
        string privilegeType = GetStringValue(record, "PRIV_TYPE");
        string categoryCode = GetStringValue(record, "CAT_PRIV");
        Privilege? privilege = null;
        if (!string.IsNullOrWhiteSpace(privilegeType) && !string.IsNullOrWhiteSpace(categoryCode))
        {
            privilege = await GetOrCreatePrivilegeAsync(privilegeType, categoryCode);
        }

        // Создаем или обновляем рецепт
        string prescriptionNumber = GetStringValue(record, "REC_NUMBER");
        DateTime? prescriptionDate = GetDateTimeValue(record, "REC_DATE");
        bool isRealised = GetBooleanValue(record, "IS_REALISED");
        DateTime? releaseDate = GetDateTimeValue(record, "RELEASE_DATE");
        decimal? packCount = GetDecimalValue(record, "PACK_COUNT");

        if (string.IsNullOrWhiteSpace(prescriptionNumber))
        {
            throw new InvalidOperationException("Отсутствует номер рецепта");
        }

        await CreateOrUpdatePrescriptionAsync(
            patient,
            medication,
            doctor,
            privilege,
            prescriptionNumber,
            prescriptionDate,
            isRealised,
            releaseDate,
            packCount,
            isRevoked,
            isDeleted);

        result.CreatedCount++;
    }

    private static void ValidateRecord(XElement record)
    {
        // Проверяем обязательные поля
        (string, string)[] requiredFields =
        [
            ("PAT_FIO", "ФИО пациента"),
            ("PAT_CARD", "Номер карты пациента"), 
            ("MED_NAME", "Название препарата"),
            ("REC_NUMBER", "Номер рецепта"),
        ];

        foreach ((string fieldName, string fieldDescription) in requiredFields)
        {
            string value = GetStringValue(record, fieldName);
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException($"Отсутствует обязательное поле: {fieldDescription}");
            }
        }

        // Проверяем корректность дат
        DateTime? recDate = GetDateTimeValue(record, "REC_DATE");
        if (recDate.HasValue && recDate.Value > DateTime.Now)
        {
            throw new InvalidOperationException("Дата рецепта не может быть в будущем");
        }

        DateTime? releaseDate = GetDateTimeValue(record, "RELEASE_DATE");
        if (releaseDate.HasValue && releaseDate.Value > DateTime.Now)
        {
            throw new InvalidOperationException("Дата выдачи не может быть в будущем");
        }

        // Проверяем корректность количества
        decimal? packCount = GetDecimalValue(record, "PACK_COUNT");
        if (packCount is <= 0)
        {
            throw new InvalidOperationException("Количество упаковок должно быть больше нуля");
        }
    }

    private async Task<Patient> GetOrCreatePatientAsync(string fullName, string cardNumber)
    {
        Patient? patient = await context.Patients
           .FirstOrDefaultAsync(p => p.CardNumber == cardNumber);

        if (patient == null)
        {
            patient = new Patient(fullName, cardNumber);
            context.Patients.Add(patient);
        }
        // Примечание: обновление ФИО пациента не реализовано из-за private init
        // В реальном приложении нужно добавить метод UpdateFullName в сущность

        return patient;
    }

    private async Task<Medication> GetOrCreateMedicationAsync(string name, string dose, string dosageForm)
    {
        Medication? medication = await context.Medications
           .FirstOrDefaultAsync(m => m.Name == name && m.Dose == dose && m.DosageForm == dosageForm);

        if (medication == null)
        {
            medication = new Medication(name, dose, dosageForm);
            context.Medications.Add(medication);
        }

        return medication;
    }

    private async Task<Doctor> GetOrCreateDoctorAsync(string fullName)
    {
        Doctor? doctor = await context.Doctors
           .FirstOrDefaultAsync(d => d.FullName == fullName);

        if (doctor != null) return doctor;

        doctor = new Doctor(fullName);
        context.Doctors.Add(doctor);

        return doctor;
    }

    private async Task<Privilege> GetOrCreatePrivilegeAsync(string privilegeType, string categoryCode)
    {
        PrivilegeType privilegeTypeEnum = ParsePrivilegeType(privilegeType);

        Privilege? privilege = await context.Privileges
           .FirstOrDefaultAsync(p => p.PrivilegeType == privilegeTypeEnum && p.CategoryCode == categoryCode);

        if (privilege == null)
        {
            privilege = new Privilege(privilegeTypeEnum, categoryCode);
            context.Privileges.Add(privilege);
        }

        return privilege;
    }

    private async Task CreateOrUpdatePrescriptionAsync(
        Patient patient,
        Medication medication,
        Doctor? doctor,
        Privilege? privilege,
        string prescriptionNumber,
        DateTime? prescriptionDate,
        bool isRealised,
        DateTime? releaseDate,
        decimal? packCount,
        bool isRevoked,
        bool isDeleted)
    {
        Prescription? prescription = await context.Prescriptions
           .FirstOrDefaultAsync(p => p.PrescriptionNumber == prescriptionNumber);

        if (prescription == null)
        {
            prescription = new Prescription(
                prescriptionNumber,
                prescriptionDate,
                isRealised: isRealised,
                releaseDate: releaseDate,
                isRevoked: isRevoked,
                isDeleted: isDeleted,
                packCount: packCount,
                patientId: patient.Id,
                medicationId: medication.Id,
                doctorId: doctor?.Id,
                privilegeId: privilege?.Id);

            context.Prescriptions.Add(prescription);
        }
    }

    private static string GetStringValue(XElement element, string fieldName) =>
        element.Element(fieldName)?.Value.Trim() ?? string.Empty;

    private static bool GetBooleanValue(XElement element, string fieldName)
    {
        string value = GetStringValue(element, fieldName);

        return value == "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase);
    }

    private static DateTime? GetDateTimeValue(XElement element, string fieldName)
    {
        string value = GetStringValue(element, fieldName);

        if (string.IsNullOrWhiteSpace(value))
            return null;

        if (DateTime.TryParse(value, out DateTime date))
            return date;

        return null;
    }

    private static decimal? GetDecimalValue(XElement element, string fieldName)
    {
        string value = GetStringValue(element, fieldName);

        if (string.IsNullOrWhiteSpace(value))
            return null;

        if (decimal.TryParse(value, out decimal decimalValue))
            return decimalValue;

        return null;
    }

    private static PrivilegeType ParsePrivilegeType(string value)
    {
        return value.ToLower() switch
        {
            "фед." => PrivilegeType.Federal,
            "рег." => PrivilegeType.Regional,
            _ => throw new ArgumentOutOfRangeException(nameof(value), value),
        };
    }
}