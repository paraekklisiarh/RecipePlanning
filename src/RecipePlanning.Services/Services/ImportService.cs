using System.Diagnostics;

namespace RecipePlanning.Services.Services;

public class ImportService(IRecipePlanningDbContext context, ILogger<ImportService> logger) : IImportService
{
    #region XML Field Constants
    
    // Patient fields
    private const string PatFio = "PAT_FIO";
    private const string CardNumb = "CARD_NUMB";
    
    // Medication fields
    private const string MedName = "MED_NAME";
    private const string Dose = "DOSE";
    private const string MfName = "MF_NAME";
    
    // Doctor fields
    private const string EmpFio = "EMP_FIO";
    
    // Privilege fields
    private const string PrivType = "PRIV_TYPE";
    private const string CatPriv = "CAT_PRIV";
    
    // Prescription fields
    private const string RecNumb = "REC_NUMB";
    private const string RecDate = "REC_DATE";
    private const string RecExpperiod = "REC_EXPPERIOD";
    private const string IsRealised = "IS_REALISED";
    private const string ReleaseDate = "RELEASE_DATE";
    private const string PackCount = "PACK_COUNT";
    private const string PackNumb = "PACK_NUMB";
    private const string IsRevoked = "IS_REVOKED";
    private const string IsDelete = "IS_DELETE";
    
    #endregion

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
            List<XElement> records = doc.Descendants("row").ToList();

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
            List<XElement> records = doc.Descendants("row").ToList();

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
        // Проверяем, что рецепт не отозван и не удален
        bool isRevoked = GetBooleanValue(record, IsRevoked);
        bool isDeleted = GetBooleanValue(record, IsDelete);

        if (isRevoked || isDeleted)
        {
            result.SkippedCount++;
            return;
        }

        // Получаем или создаем пациента
        string patientFullName = GetStringValue(record, PatFio);
        string patientCardNumber = GetStringValue(record, CardNumb);

        if (string.IsNullOrWhiteSpace(patientFullName) || string.IsNullOrWhiteSpace(patientCardNumber))
        {
            throw new InvalidOperationException("Отсутствуют обязательные данные пациента");
        }

        Patient patient = await GetOrCreatePatientAsync(patientFullName, patientCardNumber);

        // Получаем или создаем препарат
        string medicationName = GetStringValue(record, MedName);
        string medicationDose = GetStringValue(record, Dose);
        string medicationDosageForm = GetStringValue(record, MfName);

        if (string.IsNullOrWhiteSpace(medicationName))
        {
            throw new InvalidOperationException("Отсутствует название препарата");
        }

        Medication medication = await GetOrCreateMedicationAsync(medicationName, medicationDose, medicationDosageForm);

        // Получаем или создаем врача
        string doctorFullName = GetStringValue(record, EmpFio);
        Doctor? doctor = null;
        if (!string.IsNullOrWhiteSpace(doctorFullName))
        {
            doctor = await GetOrCreateDoctorAsync(doctorFullName);
        }

        // Получаем или создаем льготу
        string privilegeType = GetStringValue(record, PrivType);
        string categoryCode = GetStringValue(record, CatPriv);
        Privilege? privilege = null;
        if (!string.IsNullOrWhiteSpace(privilegeType) && !string.IsNullOrWhiteSpace(categoryCode))
        {
            privilege = await GetOrCreatePrivilegeAsync(privilegeType, categoryCode);
        }

        // Создаем или обновляем рецепт
        string prescriptionNumber = GetStringValue(record, RecNumb);
        DateTime? prescriptionDate = GetDateTimeValue(record, RecDate);
        int? expirationPeriod = GetIntValue(record, RecExpperiod);
        bool isRealised = GetBooleanValue(record, IsRealised);
        DateTime? releaseDate = GetDateTimeValue(record, ReleaseDate);
        decimal? packCount = GetDecimalValue(record, PackCount);
        int? packNumber = GetIntValue(record, PackNumb);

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
            expirationPeriod,
            isRealised,
            releaseDate,
            packCount,
            packNumber,
            isRevoked,
            isDeleted);

        result.CreatedCount++;
    }

    private static void ValidateRecord(XElement record)
    {
        // Проверяем обязательные поля
        (string, string)[] requiredFields =
        [
            (PatFio, "ФИО пациента"),
            (CardNumb, "Номер карты пациента"), 
            (MedName, "Название препарата"),
            (RecNumb, "Номер рецепта"),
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
        DateTime? recDate = GetDateTimeValue(record, RecDate);
        if (recDate.HasValue && recDate.Value > DateTime.UtcNow)
        {
            throw new InvalidOperationException("Дата рецепта не может быть в будущем");
        }

        DateTime? releaseDate = GetDateTimeValue(record, ReleaseDate);
        if (releaseDate.HasValue && releaseDate.Value > DateTime.UtcNow)
        {
            throw new InvalidOperationException("Дата выдачи не может быть в будущем");
        }

        // Проверяем корректность количества
        decimal? packCount = GetDecimalValue(record, PackCount);
        if (packCount is <= 0)
        {
            throw new InvalidOperationException("Количество упаковок должно быть больше нуля");
        }
    }

    private async Task<Patient> GetOrCreatePatientAsync(string fullName, string cardNumber)
    {
        // Сначала ищем в уже добавленных в контекст пациентах
        Patient? patient = context.Patients.Local
           .FirstOrDefault(p => p.CardNumber == cardNumber);

        if (patient != null) return patient;

        // Если не найден локально, ищем в базе данных
        patient = await context.Patients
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
        // Сначала ищем в уже добавленных в контекст препаратах
        Medication? medication = context.Medications.Local
           .FirstOrDefault(m => m.Name == name && m.Dose == dose && m.DosageForm == dosageForm);

        if (medication != null) return medication;

        // Если не найден локально, ищем в базе данных
        medication = await context.Medications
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
        // Сначала ищем в уже добавленных в контекст врачах
        Doctor? doctor = context.Doctors.Local
           .FirstOrDefault(d => d.FullName == fullName);

        if (doctor != null) return doctor;

        // Если не найден локально, ищем в базе данных
        doctor = await context.Doctors
           .FirstOrDefaultAsync(d => d.FullName == fullName);

        if (doctor != null) return doctor;

        // Создаем нового врача
        doctor = new Doctor(fullName);
        context.Doctors.Add(doctor);

        return doctor;
    }

    private async Task<Privilege> GetOrCreatePrivilegeAsync(string privilegeType, string categoryCode)
    {
        PrivilegeType privilegeTypeEnum = ParsePrivilegeType(privilegeType);

        // Сначала ищем в уже добавленных в контекст льготах
        Privilege? privilege = context.Privileges.Local
           .FirstOrDefault(p => p.PrivilegeType == privilegeTypeEnum && p.CategoryCode == categoryCode);

        if (privilege != null) return privilege;

        // Если не найден локально, ищем в базе данных
        privilege = await context.Privileges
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
        int? expirationPeriod,
        bool isRealised,
        DateTime? releaseDate,
        decimal? packCount,
        int? packNumber,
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
                expirationPeriod,
                isRealised: isRealised,
                releaseDate: releaseDate,
                isRevoked: isRevoked,
                isDeleted: isDeleted,
                packCount: packCount,
                packNumber: packNumber,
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
        {
            // PostgreSQL требует UTC время для timestamp with time zone
            // Если Kind не указан, считаем что это локальное время и конвертируем в UTC
            if (date.Kind == DateTimeKind.Unspecified)
            {
                date = DateTime.SpecifyKind(date, DateTimeKind.Local);
            }
            return date.ToUniversalTime();
        }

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

    private static int? GetIntValue(XElement element, string fieldName)
    {
        string value = GetStringValue(element, fieldName);

        if (string.IsNullOrWhiteSpace(value))
            return null;

        if (int.TryParse(value, out int intValue))
            return intValue;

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