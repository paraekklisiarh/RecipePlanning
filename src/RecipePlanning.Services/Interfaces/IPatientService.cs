namespace RecipePlanning.Services.Interfaces;

/// <summary>
///     Сервис для работы с пациентами
/// </summary>
public interface IPatientService
{
    /// <summary>
    ///     Поиск пациентов с пагинацией
    /// </summary>
    Task<PaginatedResultDto<PatientDto>> SearchPatientsAsync(PatientSearchDto searchDto);

    /// <summary>
    ///     Получить пациента по идентификатору
    /// </summary>
    Task<PatientDto?> GetPatientByIdAsync(Guid id);

    /// <summary>
    ///     Получить рецепты пациента
    /// </summary>
    Task<List<PrescriptionDto>> GetPatientPrescriptionsAsync(Guid patientId);

    /// <summary>
    ///     Создать пациента
    /// </summary>
    Task<PatientDto> CreatePatientAsync(CreatePatientDto createDto);

    /// <summary>
    ///     Удалить пациента
    /// </summary>
    Task<bool> DeletePatientAsync(Guid id);
}