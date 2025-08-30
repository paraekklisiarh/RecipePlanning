namespace RecipePlanning.Services.Services;

/// <summary>
///     Сервис для работы с потребностями пациентов в препаратах
/// </summary>
public class PatientMedicationNeedService(
    IRecipePlanningDbContext context,
    ILogger<PatientMedicationNeedService> logger,
    PatientMedicationNeedMapper needMapper
) : IPatientMedicationNeedService
{
    /// <summary>
    ///     Получить потребности пациента в препаратах
    /// </summary>
    public async Task<List<PatientMedicationNeedDto>> GetPatientNeedsAsync(Guid patientId)
    {
        try
        {
            logger.LogInformation("Получение потребностей пациента: {PatientId}", patientId);

            List<PatientMedicationNeed> needs = await context.PatientMedicationNeeds
               .Include(pmn => pmn.Patient)
               .Include(pmn => pmn.Medication)
               .Where(pmn => pmn.PatientId == patientId)
               .ToListAsync();

            List<PatientMedicationNeedDto> result = needs.Select(need => needMapper.ToDto(need)).ToList();

            logger.LogInformation("Найдено {Count} потребностей для пациента {PatientId}", result.Count, patientId);

            return result;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при получении потребностей пациента: {PatientId}", patientId);

            throw;
        }
    }

    /// <summary>
    ///     Получить потребность пациента по идентификатору
    /// </summary>
    public async Task<PatientMedicationNeedDto?> GetPatientNeedByIdAsync(Guid patientId, Guid needId)
    {
        try
        {
            logger.LogInformation("Получение потребности пациента {PatientId} по ID {NeedId}", patientId, needId);

            PatientMedicationNeed? need = await context.PatientMedicationNeeds
               .Include(pmn => pmn.Patient)
               .Include(pmn => pmn.Medication)
               .FirstOrDefaultAsync(pmn => pmn.PatientId == patientId && pmn.Id == needId);

            if (need == null)
            {
                logger.LogWarning("Потребность пациента {PatientId} с ID {NeedId} не найдена", patientId, needId);

                return null;
            }

            PatientMedicationNeedDto result = needMapper.ToDto(need);

            logger.LogInformation("Потребность пациента {PatientId} с ID {NeedId} успешно загружена", patientId, needId);

            return result;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при получении потребности пациента {PatientId} с ID {NeedId}", patientId, needId);

            throw;
        }
    }

    /// <summary>
    ///     Создать потребность пациента в препарате
    /// </summary>
    public async Task<PatientMedicationNeedDto> CreatePatientNeedAsync(CreatePatientMedicationNeedDto createDto)
    {
        try
        {
            logger.LogInformation("Создание потребности пациента {PatientId} в препарате {MedicationId}",
                createDto.PatientId,
                createDto.MedicationId);

            // Проверяем существование пациента
            Patient? patient = await context.Patients.FindAsync(createDto.PatientId);
            if (patient == null)
            {
                throw new InvalidOperationException($"Пациент с ID {createDto.PatientId} не найден");
            }

            // Проверяем существование препарата
            Medication? medication = await context.Medications.FindAsync(createDto.MedicationId);
            if (medication == null)
            {
                throw new InvalidOperationException($"Препарат с ID {createDto.MedicationId} не найден");
            }

            // Проверяем уникальность потребности
            bool existingNeed = await context.PatientMedicationNeeds
               .AnyAsync(pmn => pmn.PatientId == createDto.PatientId && pmn.MedicationId == createDto.MedicationId);

            if (existingNeed)
            {
                throw new InvalidOperationException(
                    $"Потребность пациента {createDto.PatientId} в препарате {createDto.MedicationId} уже существует");
            }

            // Валидируем данные
            ValidateNeedData(createDto.DailyNeed, createDto.NeedType, createDto.DaysInterval);

            // Создаем потребность
            PatientMedicationNeed need = needMapper.ToEntity(createDto);
            context.PatientMedicationNeeds.Add(need);
            await context.SaveChangesAsync();

            // Загружаем связанные данные для маппинга
            await context.PatientMedicationNeeds.Entry(need)
               .Reference(pmn => pmn.Patient)
               .LoadAsync();

            await context.PatientMedicationNeeds.Entry(need)
               .Reference(pmn => pmn.Medication)
               .LoadAsync();

            PatientMedicationNeedDto result = needMapper.ToDto(need);

            logger.LogInformation("Потребность пациента {PatientId} в препарате {MedicationId} успешно создана",
                createDto.PatientId,
                createDto.MedicationId);

            return result;
        }
        catch (Exception ex)
        {
            logger.LogError(ex,
                "Ошибка при создании потребности пациента {PatientId} в препарате {MedicationId}",
                createDto.PatientId,
                createDto.MedicationId);

            throw;
        }
    }

    /// <summary>
    ///     Обновить потребность пациента в препарате
    /// </summary>
    public async Task<PatientMedicationNeedDto?> UpdatePatientNeedAsync(
        Guid patientId,
        Guid needId,
        UpdatePatientMedicationNeedDto updateDto)
    {
        try
        {
            logger.LogInformation("Обновление потребности пациента {PatientId} с ID {NeedId}", patientId, needId);

            PatientMedicationNeed? need = await context.PatientMedicationNeeds
               .Include(pmn => pmn.Patient)
               .Include(pmn => pmn.Medication)
               .FirstOrDefaultAsync(pmn => pmn.PatientId == patientId && pmn.Id == needId);

            if (need == null)
            {
                logger.LogWarning("Потребность пациента {PatientId} с ID {NeedId} не найдена", patientId, needId);

                return null;
            }

            // Валидируем данные
            ValidateNeedData(updateDto.DailyNeed, updateDto.NeedType, updateDto.DaysInterval);

            // Обновляем данные
            need.DailyNeed = updateDto.DailyNeed;
            need.NeedType = updateDto.NeedType;
            need.DaysInterval = updateDto.DaysInterval;

            await context.SaveChangesAsync();

            PatientMedicationNeedDto result = needMapper.ToDto(need);

            logger.LogInformation("Потребность пациента {PatientId} с ID {NeedId} успешно обновлена", patientId, needId);

            return result;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при обновлении потребности пациента {PatientId} с ID {NeedId}", patientId, needId);

            throw;
        }
    }

    /// <summary>
    ///     Удалить потребность пациента в препарате
    /// </summary>
    public async Task<bool> DeletePatientNeedAsync(Guid patientId, Guid needId)
    {
        try
        {
            logger.LogInformation("Удаление потребности пациента {PatientId} с ID {NeedId}", patientId, needId);

            PatientMedicationNeed? need = await context.PatientMedicationNeeds
               .FirstOrDefaultAsync(pmn => pmn.PatientId == patientId && pmn.Id == needId);

            if (need == null)
            {
                logger.LogWarning("Потребность пациента {PatientId} с ID {NeedId} не найдена", patientId, needId);

                return false;
            }

            context.PatientMedicationNeeds.Remove(need);
            await context.SaveChangesAsync();

            logger.LogInformation("Потребность пациента {PatientId} с ID {NeedId} успешно удалена", patientId, needId);

            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при удалении потребности пациента {PatientId} с ID {NeedId}", patientId, needId);

            throw;
        }
    }

    /// <summary>
    ///     Валидация данных потребности
    /// </summary>
    private static void ValidateNeedData(decimal dailyNeed, NeedType needType, int? daysInterval)
    {
        if (dailyNeed <= 0)
        {
            throw new ArgumentException("Потребность в день должна быть больше нуля", nameof(dailyNeed));
        }

        switch (needType)
        {
            case NeedType.Daily when daysInterval.HasValue:
                throw new ArgumentException("Для ежедневной потребности интервал в днях не должен быть указан", nameof(daysInterval));

            case NeedType.Interval when !daysInterval.HasValue:
                throw new ArgumentException("Для интервальной потребности должен быть указан интервал в днях", nameof(daysInterval));

            case NeedType.Interval when daysInterval <= 0:
                throw new ArgumentException("Интервал в днях должен быть больше нуля", nameof(daysInterval));

            default:
                return;
        }
    }
}