namespace RecipePlanning.Services.Services;

/// <summary>
///     Сервис для работы с пациентами
/// </summary>
public class PatientService(
    IRecipePlanningDbContext context,
    ILogger<PatientService> logger,
    PatientMapper patientMapper,
    MedicationMapper medicationMapper,
    PatientMedicationNeedMapper needMapper
) : IPatientService
{
    /// <summary>
    ///     Поиск пациентов с пагинацией
    /// </summary>
    public async Task<PaginatedResultDto<PatientDto>> SearchPatientsAsync(PatientSearchDto searchDto)
    {
        try
        {
            logger.LogInformation("Поиск пациентов с параметрами: {SearchTerm}, Page: {Page}, PageSize: {PageSize}",
                searchDto.SearchTerm,
                searchDto.Page,
                searchDto.PageSize);

            IQueryable<Patient> query = context.Patients.AsQueryable();

            // Применяем фильтр поиска с использованием EF.Functions.Like
            if (!string.IsNullOrWhiteSpace(searchDto.SearchTerm))
            {
                string searchTerm = $"%{searchDto.SearchTerm.Trim()}%";
                query = query.Where(p =>
                    EF.Functions.Like(p.FullName, searchTerm) ||
                    EF.Functions.Like(p.CardNumber, searchTerm));
            }

            // Получаем общее количество записей
            int totalCount = await query.CountAsync();

            // Применяем пагинацию
            int skip = (searchDto.Page - 1) * searchDto.PageSize;
            List<Patient> patients = await query
               .Include(p => p.Prescriptions)
               .ThenInclude(pr => pr.Medication)
               .Include(p => p.Prescriptions)
               .ThenInclude(pr => pr.Privilege)
               .Include(p => p.MedicationNeeds)
               .Skip(skip)
               .Take(searchDto.PageSize)
               .ToListAsync();

            // Маппим в DTO с использованием Mapperly
            List<PatientDto> patientDtos = patients.Select(p => patientMapper.ToDto(p)).ToList();

            // Рассчитываем пагинацию
            int totalPages = (int)Math.Ceiling((double)totalCount / searchDto.PageSize);
            PaginationDto pagination = new()
            {
                Page = searchDto.Page,
                PageSize = searchDto.PageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasNextPage = searchDto.Page < totalPages,
                HasPreviousPage = searchDto.Page > 1,
            };

            PaginatedResultDto<PatientDto> result = new()
            {
                Items = patientDtos,
                Pagination = pagination,
            };

            logger.LogInformation("Найдено {Count} пациентов", totalCount);

            return result;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при поиске пациентов");

            throw;
        }
    }

    /// <summary>
    ///     Получить пациента по идентификатору с полной иерархией льгот и препаратов
    /// </summary>
    public async Task<PatientDto?> GetPatientByIdAsync(Guid id)
    {
        try
        {
            logger.LogInformation("Получение пациента по ID: {PatientId}", id);

            Patient? patient = await context.Patients
               .AsNoTracking()
               .AsSplitQuery()
               .Include(p => p.Prescriptions)
               .ThenInclude(pr => pr.Medication)
               .Include(p => p.Prescriptions)
               .ThenInclude(pr => pr.Privilege)
               .Include(p => p.MedicationNeeds)
               .ThenInclude(pmn => pmn.Medication)
               .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null)
            {
                logger.LogWarning("Пациент с ID {PatientId} не найден", id);

                return null;
            }

            // Получаем периоды обеспеченности для расчета статуса
            List<CoveragePeriod> coveragePeriods = await context.CoveragePeriods
               .Where(cp => cp.PatientId == id)
               .ToListAsync();

            // Маппим пациента в DTO
            PatientDto patientDto = patientMapper.ToDto(patient);

            // Строим иерархию льгот и препаратов
            List<PatientPrivilegeDto> privileges = patient.Prescriptions
               .Where(pr => pr.Privilege != null)
               .GroupBy(pr => pr.Privilege!.PrivilegeType)
               .Select(g => new PatientPrivilegeDto
                {
                    PrivilegeType = g.Key.ToString(),
                    PrivilegeCodes = g.GroupBy(pr => pr.Privilege!.CategoryCode)
                       .Select(cg => new PatientPrivilegeCodeDto
                        {
                            CategoryCode = cg.Key,
                            Medications = cg.Select(pr => new PatientMedicationInPrivilegeDto
                                {
                                    Medication = medicationMapper.ToDto(pr.Medication),
                                    PatientNeed = patient.MedicationNeeds
                                       .Where(pmn => pmn.MedicationId == pr.MedicationId)
                                       .OrderByDescending(pnm => pnm.CreatedAt)
                                       .Select(needMapper.ToDto)
                                       .FirstOrDefault(),
                                    CoverageEndDate = CalculateCoverageEndDate(coveragePeriods, pr.MedicationId),
                                    Status = CalculateCoverageStatus(coveragePeriods, pr.MedicationId),
                                })
                               .ToList(),
                        })
                       .ToList(),
                })
               .ToList();

            // Обновляем DTO с иерархией льгот
            patientDto = patientDto with
            {
                Privileges = privileges,
            };

            logger.LogInformation("Пациент {PatientId} успешно загружен", id);

            return patientDto;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при получении пациента по ID: {PatientId}", id);

            throw;
        }
    }

    /// <summary>
    ///     Создать пациента
    /// </summary>
    public async Task<PatientDto> CreatePatientAsync(CreatePatientDto createDto)
    {
        try
        {
            logger.LogInformation("Создание пациента: {FullName}, {CardNumber}",
                createDto.FullName,
                createDto.CardNumber);

            // Проверяем уникальность номера карты
            Patient? existingPatient = await context.Patients
               .FirstOrDefaultAsync(p => p.CardNumber == createDto.CardNumber);

            if (existingPatient != null)
            {
                throw new InvalidOperationException($"Пациент с номером карты {createDto.CardNumber} уже существует");
            }

            // Маппим DTO в Entity
            Patient patient = patientMapper.ToEntity(createDto);
            context.Patients.Add(patient);
            await context.SaveChangesAsync();

            // Маппим обратно в DTO
            PatientDto patientDto = patientMapper.ToDto(patient);

            logger.LogInformation("Пациент {PatientId} успешно создан", patient.Id);

            return patientDto;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при создании пациента");

            throw;
        }
    }

    /// <summary>
    ///     Удалить пациента (если нет связанных данных)
    /// </summary>
    public async Task<bool> DeletePatientAsync(Guid id)
    {
        try
        {
            logger.LogInformation("Удаление пациента: {PatientId}", id);

            Patient? patient = await context.Patients
               .Include(p => p.Prescriptions)
               .Include(p => p.MedicationNeeds)
               .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null)
            {
                logger.LogWarning("Пациент с ID {PatientId} не найден", id);

                return false;
            }

            context.Patients.Remove(patient);
            await context.SaveChangesAsync();

            logger.LogInformation("Пациент {PatientId} успешно удален", id);

            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при удалении пациента: {PatientId}", id);

            throw;
        }
    }

    /// <summary>
    ///     Рассчитать дату окончания обеспеченности для препарата
    /// </summary>
    private static DateTime? CalculateCoverageEndDate(List<CoveragePeriod> coveragePeriods, Guid medicationId)
    {
        CoveragePeriod? period = coveragePeriods
           .Where(cp => cp.MedicationId == medicationId)
           .OrderByDescending(cp => cp.EndDate)
           .FirstOrDefault();

        return period?.EndDate;
    }

    /// <summary>
    ///     Рассчитать статус обеспеченности для препарата
    /// </summary>
    private static CoverageStatus CalculateCoverageStatus(List<CoveragePeriod> coveragePeriods, Guid medicationId)
    {
        CoveragePeriod? period = coveragePeriods
           .Where(cp => cp.MedicationId == medicationId)
           .OrderByDescending(cp => cp.EndDate)
           .FirstOrDefault();

        if (period is null)
            return CoverageStatus.NoCoverage;

        DateTime latestEndDate = period.EndDate;
        double daysUntilEnd = (latestEndDate - DateTime.UtcNow).TotalDays;

        return daysUntilEnd switch
        {
            > 30 => CoverageStatus.Sufficient,
            > 7 => CoverageStatus.EndingSoon,
            _ => CoverageStatus.NoCoverage,
        };
    }
}