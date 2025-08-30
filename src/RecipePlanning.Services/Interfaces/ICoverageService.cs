namespace RecipePlanning.Services.Interfaces;

/// <summary>
///     Сервис для работы с обеспеченностью
/// </summary>
public interface ICoverageService
{
    /// <summary>
    ///     Получить отчет по обеспеченности пациента
    /// </summary>
    Task<PatientCoverageReportDto?> GetPatientCoverageReportAsync(Guid patientId);

    /// <summary>
    ///     Пересчитать обеспеченность для всех пациентов
    /// </summary>
    Task CalculateCoverageForAllPatientsAsync();

    /// <summary>
    ///     Пересчитать обеспеченность для конкретного пациента
    /// </summary>
    Task CalculateCoverageForPatientAsync(Guid patientId);

    /// <summary>
    ///     Получить периоды обеспеченности пациента по препарату
    /// </summary>
    Task<List<CoveragePeriodDto>> GetPatientMedicationCoverageAsync(Guid patientId, Guid medicationId);
}