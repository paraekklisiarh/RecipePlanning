namespace RecipePlanning.Services.Services;

/// <summary>
///     Сервис для работы с обеспеченностью пациентов препаратами
/// </summary>
public class CoverageService(
    IRecipePlanningDbContext context,
    ILogger<CoverageService> logger,
    CoverageMapper coverageMapper,
    PatientMapper patientMapper
) : ICoverageService
{
    /// <summary>
    ///     Получить отчет по обеспеченности пациента
    /// </summary>
    public async Task<PatientCoverageReportDto?> GetPatientCoverageReportAsync(Guid patientId)
    {
        try
        {
            logger.LogInformation("Получение отчета по обеспеченности пациента: {PatientId}", patientId);

            // Получаем пациента с потребностями в препаратах
            Patient? patient = await context.Patients
               .Include(p => p.MedicationNeeds)
               .ThenInclude(pmn => pmn.Medication)
               .FirstOrDefaultAsync(p => p.Id == patientId);

            if (patient == null)
            {
                logger.LogWarning("Пациент с ID {PatientId} не найден", patientId);

                return null;
            }

            // Получаем периоды обеспеченности для пациента
            List<CoveragePeriod> coveragePeriods = await context.CoveragePeriods
               .Include(cp => cp.Medication)
               .Include(cp => cp.Prescription)
               .Where(cp => cp.PatientId == patientId)
               .AsNoTracking()
               .ToListAsync();

            // Группируем периоды по препаратам
            List<MedicationCoverageDto> medicationCoverages = patient.MedicationNeeds.Select(need => new MedicationCoverageDto
                {
                    Medication = new MedicationDto
                    {
                        Id = need.Medication.Id,
                        Name = need.Medication.Name,
                        Dose = need.Medication.Dose,
                        DosageForm = need.Medication.DosageForm,
                        PrescriptionsCount = 0, // Будет рассчитано отдельно
                    },
                    PatientNeed = new PatientMedicationNeedDto
                    {
                        Id = need.Id,
                        PatientId = need.PatientId,
                        MedicationId = need.MedicationId,
                        DailyNeed = need.DailyNeed,
                        NeedType = need.NeedType,
                        DaysInterval = need.DaysInterval,
                        CreatedAt = need.CreatedAt,
                        Patient = patientMapper.ToDto(patient),
                        Medication = new MedicationDto
                        {
                            Id = need.Medication.Id,
                            Name = need.Medication.Name,
                            Dose = need.Medication.Dose,
                            DosageForm = need.Medication.DosageForm,
                            PrescriptionsCount = 0,
                        },
                    },
                    CoveragePeriods = coveragePeriods
                       .Where(cp => cp.MedicationId == need.MedicationId)
                       .Select(coverageMapper.ToDto)
                       .ToList(),
                    CoverageEndDate = CalculateCoverageEndDate(coveragePeriods, need.MedicationId),
                    Status = CalculateCoverageStatus(coveragePeriods, need.MedicationId),
                })
               .ToList();

            PatientCoverageReportDto report = new()
            {
                Patient = patientMapper.ToDto(patient),
                MedicationCoverages = medicationCoverages,
                LastUpdated = DateTime.UtcNow,
            };

            logger.LogInformation("Отчет по обеспеченности пациента {PatientId} успешно сформирован", patientId);

            return report;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при получении отчета по обеспеченности пациента: {PatientId}", patientId);

            throw;
        }
    }

    /// <summary>
    ///     Пересчитать обеспеченность для всех пациентов
    /// </summary>
    public async Task CalculateCoverageForAllPatientsAsync()
    {
        try
        {
            logger.LogInformation("Начинаем пересчет обеспеченности для всех пациентов");

            // Получаем всех пациентов с потребностями
            List<Patient> patients = await context.Patients
               .Include(p => p.MedicationNeeds)
               .Include(p => p.Prescriptions.Where(pr => pr.IsRealised && pr.ReleaseDate.HasValue))
               .ToListAsync();

            int processedCount = 0;
            foreach (Patient patient in patients)
            {
                await CalculateCoverageForPatientAsync(patient.Id);
                processedCount++;
            }

            logger.LogInformation("Пересчет обеспеченности завершен. Обработано {Count} пациентов", processedCount);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при пересчете обеспеченности для всех пациентов");

            throw;
        }
    }

    /// <summary>
    ///     Пересчитать обеспеченность для конкретного пациента
    /// </summary>
    public async Task CalculateCoverageForPatientAsync(Guid patientId)
    {
        try
        {
            logger.LogInformation("Пересчет обеспеченности для пациента: {PatientId}", patientId);

            // Получаем пациента с потребностями и рецептами
            Patient? patient = await context.Patients
               .Include(p => p.MedicationNeeds)
               .Include(p => p.Prescriptions.Where(pr => pr.IsRealised && pr.ReleaseDate.HasValue))
               .FirstOrDefaultAsync(p => p.Id == patientId);

            if (patient == null)
            {
                logger.LogWarning("Пациент с ID {PatientId} не найден", patientId);

                return;
            }

            // Удаляем существующие периоды обеспеченности для пациента
            List<CoveragePeriod> existingPeriods = await context.CoveragePeriods
               .Where(cp => cp.PatientId == patientId)
               .ToListAsync();

            context.CoveragePeriods.RemoveRange(existingPeriods);

            // Рассчитываем новые периоды обеспеченности
            List<CoveragePeriod> newPeriods = [];

            foreach (PatientMedicationNeed need in patient.MedicationNeeds)
            {
                // Получаем рецепты пациента по данному препарату
                List<Prescription> prescriptions = patient.Prescriptions
                   .Where(pr => pr.MedicationId == need.MedicationId && pr.IsRealised && pr.ReleaseDate.HasValue)
                   .ToList();

                foreach (Prescription prescription in prescriptions)
                {
                    if (prescription is not { PackCount: not null, ReleaseDate: not null, }) continue;
                    
                    // Рассчитываем период обеспеченности
                    decimal coverageDays = CalculateCoverageDays(prescription.PackCount.Value, need);
                    DateTime startDate = prescription.ReleaseDate.Value;
                    DateTime endDate = startDate.AddDays((double)coverageDays);

                    CoveragePeriod coveragePeriod = new(
                        patientId,
                        need.MedicationId,
                        prescription.Id,
                        startDate,
                        endDate,
                        coverageDays);

                    newPeriods.Add(coveragePeriod);
                }
            }

            // Сохраняем новые периоды
            context.CoveragePeriods.AddRange(newPeriods);
            await context.SaveChangesAsync();

            logger.LogInformation("Обеспеченность пациента {PatientId} пересчитана. Создано {Count} периодов",
                patientId,
                newPeriods.Count);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при пересчете обеспеченности для пациента: {PatientId}", patientId);

            throw;
        }
    }

    /// <summary>
    ///     Получить периоды обеспеченности пациента по препарату
    /// </summary>
    public async Task<List<CoveragePeriodDto>> GetPatientMedicationCoverageAsync(Guid patientId, Guid medicationId)
    {
        try
        {
            logger.LogInformation("Получение обеспеченности пациента {PatientId} по препарату {MedicationId}",
                patientId,
                medicationId);

            List<CoveragePeriod> coveragePeriods = await context.CoveragePeriods
               .Include(cp => cp.Patient)
               .Include(cp => cp.Medication)
               .Include(cp => cp.Prescription)
               .Where(cp => cp.PatientId == patientId && cp.MedicationId == medicationId)
               .OrderByDescending(cp => cp.EndDate)
               .ToListAsync();

            List<CoveragePeriodDto> result = coveragePeriods.Select(cp => coverageMapper.ToDto(cp)).ToList();

            logger.LogInformation("Найдено {Count} периодов обеспеченности", result.Count);

            return result;
        }
        catch (Exception ex)
        {
            logger.LogError(ex,
                "Ошибка при получении обеспеченности пациента {PatientId} по препарату {MedicationId}",
                patientId,
                medicationId);

            throw;
        }
    }

    /// <summary>
    ///     Рассчитать количество дней обеспеченности
    /// </summary>
    private static decimal CalculateCoverageDays(decimal packCount, PatientMedicationNeed need)
    {
        return need.NeedType switch
        {
            NeedType.Daily => packCount / need.DailyNeed,
            NeedType.Interval => packCount * (need.DaysInterval ?? 1) / need.DailyNeed,
            _ => 0,
        };
    }

    /// <summary>
    ///     Рассчитать дату окончания обеспеченности для препарата
    /// </summary>
    private static DateTime? CalculateCoverageEndDate(List<CoveragePeriod> coveragePeriods, Guid medicationId)
    {
        List<CoveragePeriod> periods = coveragePeriods
           .Where(cp => cp.MedicationId == medicationId)
           .OrderByDescending(cp => cp.EndDate)
           .ToList();

        return periods.Any()
            ? periods.First().EndDate
            : null;
    }

    /// <summary>
    ///     Рассчитать статус обеспеченности для препарата
    /// </summary>
    private static CoverageStatus CalculateCoverageStatus(List<CoveragePeriod> coveragePeriods, Guid medicationId)
    {
        List<CoveragePeriod> periods = coveragePeriods
           .Where(cp => cp.MedicationId == medicationId)
           .OrderByDescending(cp => cp.EndDate)
           .ToList();

        if (!periods.Any())
            return CoverageStatus.NoCoverage;

        DateTime latestEndDate = periods.First().EndDate;
        double daysUntilEnd = (latestEndDate - DateTime.UtcNow).TotalDays;

        return daysUntilEnd switch
        {
            > 30 => CoverageStatus.Sufficient,
            > 7 => CoverageStatus.EndingSoon,
            _ => CoverageStatus.NoCoverage,
        };
    }
}