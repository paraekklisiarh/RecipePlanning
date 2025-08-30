namespace RecipePlanning.Services.Interfaces;

/// <summary>
///     Сервис для работы с потребностями пациентов в препаратах
/// </summary>
public interface IPatientMedicationNeedService
{
    /// <summary>
    ///     Получить потребности пациента в препаратах
    /// </summary>
    Task<List<PatientMedicationNeedDto>> GetPatientNeedsAsync(Guid patientId);

    /// <summary>
    ///     Получить потребность пациента по идентификатору
    /// </summary>
    Task<PatientMedicationNeedDto?> GetPatientNeedByIdAsync(Guid patientId, Guid needId);

    /// <summary>
    ///     Создать потребность пациента в препарате
    /// </summary>
    Task<PatientMedicationNeedDto> CreatePatientNeedAsync(CreatePatientMedicationNeedDto createDto);

    /// <summary>
    ///     Обновить потребность пациента в препарате
    /// </summary>
    Task<PatientMedicationNeedDto?> UpdatePatientNeedAsync(Guid patientId, Guid needId, UpdatePatientMedicationNeedDto updateDto);

    /// <summary>
    ///     Удалить потребность пациента в препарате
    /// </summary>
    Task<bool> DeletePatientNeedAsync(Guid patientId, Guid needId);
}