namespace RecipePlanning.Core.Entities;

/// <summary>
///     Период обеспеченности пациента препаратом
/// </summary>
public class CoveragePeriod
{
    /// <summary>
    ///     Уникальный идентификатор периода обеспеченности
    /// </summary>
    public Guid Id { get; private init; }

    /// <summary>
    ///     Идентификатор пациента
    /// </summary>
    public Guid PatientId { get; private init; }

    /// <summary>
    ///     Идентификатор препарата
    /// </summary>
    public Guid MedicationId { get; private init; }

    /// <summary>
    ///     Идентификатор рецепта
    /// </summary>
    public Guid PrescriptionId { get; private init; }

    /// <summary>
    ///     Дата начала обеспеченности (RELEASE_DATE)
    /// </summary>
    public DateTime StartDate { get; private init; }

    /// <summary>
    ///     Дата окончания обеспеченности (RELEASE_DATE + Период обеспеченности)
    /// </summary>
    public DateTime EndDate { get; private init; }

    /// <summary>
    ///     Период обеспеченности в днях
    /// </summary>
    public decimal CoverageDays { get; private init; }

    /// <summary>
    ///     Пациент
    /// </summary>
    public Patient Patient { get; private init; } = null!;

    /// <summary>
    ///     Препарат
    /// </summary>
    public Medication Medication { get; private init; } = null!;

    /// <summary>
    ///     Рецепт
    /// </summary>
    public Prescription Prescription { get; private init; } = null!;

    /// <summary>
    ///     Конструктор для создания периода обеспеченности
    /// </summary>
    /// <param name="patientId">Идентификатор пациента</param>
    /// <param name="medicationId">Идентификатор препарата</param>
    /// <param name="prescriptionId">Идентификатор рецепта</param>
    /// <param name="startDate">Дата начала обеспеченности</param>
    /// <param name="endDate">Дата окончания обеспеченности</param>
    /// <param name="coverageDays">Период обеспеченности в днях</param>
    public CoveragePeriod(
        Guid patientId,
        Guid medicationId,
        Guid prescriptionId,
        DateTime startDate,
        DateTime endDate,
        decimal coverageDays)
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        MedicationId = medicationId;
        PrescriptionId = prescriptionId;
        StartDate = startDate;
        EndDate = endDate;
        CoverageDays = coverageDays;
    }

    /// <summary>
    ///     Конструктор для Entity Framework
    /// </summary>
    private CoveragePeriod()
    {
    }
}