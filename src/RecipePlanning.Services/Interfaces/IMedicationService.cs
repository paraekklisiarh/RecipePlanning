namespace RecipePlanning.Services.Interfaces;

/// <summary>
///     Сервис для работы с препаратами
/// </summary>
public interface IMedicationService
{
    /// <summary>
    ///     Поиск препаратов с пагинацией
    /// </summary>
    Task<PaginatedResultDto<MedicationDto>> SearchMedicationsAsync(MedicationSearchDto searchDto);

    /// <summary>
    ///     Получить препарат по идентификатору
    /// </summary>
    Task<MedicationDto?> GetMedicationByIdAsync(Guid id);
}