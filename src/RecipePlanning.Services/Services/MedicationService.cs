namespace RecipePlanning.Services.Services;

/// <summary>
///     Сервис для работы с препаратами
/// </summary>
public class MedicationService(
    IRecipePlanningDbContext context,
    ILogger<MedicationService> logger,
    MedicationMapper medicationMapper
) : IMedicationService
{
    /// <summary>
    ///     Поиск препаратов с пагинацией
    /// </summary>
    public async Task<PaginatedResultDto<MedicationDto>> SearchMedicationsAsync(MedicationSearchDto searchDto)
    {
        try
        {
            logger.LogInformation("Поиск препаратов с параметрами: {SearchTerm}, Page: {Page}, PageSize: {PageSize}",
                searchDto.SearchTerm,
                searchDto.Page,
                searchDto.PageSize);

            IQueryable<Medication> query = context.Medications.AsQueryable();

            // Применяем фильтр поиска с использованием EF.Functions.Like
            if (!string.IsNullOrWhiteSpace(searchDto.SearchTerm))
            {
                string searchTerm = $"%{searchDto.SearchTerm.Trim()}%";
                query = query.Where(m =>
                    EF.Functions.Like(m.Name, searchTerm) ||
                    EF.Functions.Like(m.Dose, searchTerm) ||
                    EF.Functions.Like(m.DosageForm, searchTerm));
            }

            // Получаем общее количество записей
            int totalCount = await query.CountAsync();

            // Применяем пагинацию
            int skip = (searchDto.Page - 1) * searchDto.PageSize;
            List<Medication> medications = await query
               .Include(m => m.Prescriptions)
               .Skip(skip)
               .Take(searchDto.PageSize)
               .ToListAsync();

            // Маппим в DTO с использованием Mapperly
            List<MedicationDto> medicationDtos = medications.Select(medicationMapper.ToDto).ToList();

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

            PaginatedResultDto<MedicationDto> result = new()
            {
                Items = medicationDtos,
                Pagination = pagination,
            };

            logger.LogInformation("Найдено {Count} препаратов", totalCount);

            return result;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при поиске препаратов");

            throw;
        }
    }

    /// <summary>
    ///     Получить препарат по идентификатору
    /// </summary>
    public async Task<MedicationDto?> GetMedicationByIdAsync(Guid id)
    {
        try
        {
            logger.LogInformation("Получение препарата по ID: {MedicationId}", id);

            Medication? medication = await context.Medications
               .Include(m => m.Prescriptions)
               .ThenInclude(pr => pr.Patient)
               .Include(m => m.Prescriptions)
               .ThenInclude(pr => pr.Doctor)
               .Include(m => m.Prescriptions)
               .ThenInclude(pr => pr.Privilege)
               .Include(m => m.PatientNeeds)
               .ThenInclude(pmn => pmn.Patient)
               .FirstOrDefaultAsync(m => m.Id == id);

            if (medication == null)
            {
                logger.LogWarning("Препарат с ID {MedicationId} не найден", id);

                return null;
            }

            // Маппим в DTO с использованием Mapperly
            MedicationDto medicationDto = medicationMapper.ToDto(medication);

            logger.LogInformation("Препарат {MedicationId} успешно загружен", id);

            return medicationDto;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при получении препарата по ID: {MedicationId}", id);

            throw;
        }
    }
}