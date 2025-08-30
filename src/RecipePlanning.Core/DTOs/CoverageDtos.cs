namespace RecipePlanning.Core.DTOs;

/// <summary>
///     DTO для отображения периода обеспеченности
/// </summary>
public record CoveragePeriodDto
{
    /// <summary>
    ///     Уникальный идентификатор периода обеспеченности
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    ///     Идентификатор пациента
    /// </summary>
    public required Guid PatientId { get; init; }

    /// <summary>
    ///     Идентификатор препарата
    /// </summary>
    public required Guid MedicationId { get; init; }

    /// <summary>
    ///     Идентификатор рецепта
    /// </summary>
    public required Guid PrescriptionId { get; init; }

    /// <summary>
    ///     Дата начала обеспеченности
    /// </summary>
    public required DateTime StartDate { get; init; }

    /// <summary>
    ///     Дата окончания обеспеченности
    /// </summary>
    public required DateTime EndDate { get; init; }

    /// <summary>
    ///     Период обеспеченности в днях
    /// </summary>
    public required decimal CoverageDays { get; init; }

    /// <summary>
    ///     Пациент
    /// </summary>
    public required PatientDto Patient { get; init; }

    /// <summary>
    ///     Препарат
    /// </summary>
    public required MedicationDto Medication { get; init; }

    /// <summary>
    ///     Рецепт
    /// </summary>
    public required PrescriptionDto Prescription { get; init; }
}

/// <summary>
///     DTO для отчета по обеспеченности пациента
/// </summary>
public record PatientCoverageReportDto
{
    /// <summary>
    ///     Пациент
    /// </summary>
    public required PatientDto Patient { get; init; }

    /// <summary>
    ///     Периоды обеспеченности по препаратам
    /// </summary>
    public required List<MedicationCoverageDto> MedicationCoverages { get; init; }

    /// <summary>
    ///     Дата последнего обновления
    /// </summary>
    public required DateTime LastUpdated { get; init; }
}

/// <summary>
///     DTO для обеспеченности по конкретному препарату
/// </summary>
public record MedicationCoverageDto
{
    /// <summary>
    ///     Препарат
    /// </summary>
    public required MedicationDto Medication { get; init; }

    /// <summary>
    ///     Потребность пациента в препарате
    /// </summary>
    public PatientMedicationNeedDto? PatientNeed { get; init; }

    /// <summary>
    ///     Периоды обеспеченности
    /// </summary>
    public required List<CoveragePeriodDto> CoveragePeriods { get; init; }

    /// <summary>
    ///     Дата окончания обеспеченности
    /// </summary>
    public DateTime? CoverageEndDate { get; init; }

    /// <summary>
    ///     Статус обеспеченности
    /// </summary>
    public CoverageStatus Status { get; init; }
}

/// <summary>
///     Статус обеспеченности
/// </summary>
public enum CoverageStatus
{
    /// <summary>
    ///     Обеспеченность отсутствует
    /// </summary>
    NoCoverage,

    /// <summary>
    ///     Обеспеченность заканчивается в ближайшее время (менее 30 дней)
    /// </summary>
    EndingSoon,

    /// <summary>
    ///     Обеспеченность достаточная
    /// </summary>
    Sufficient,
}