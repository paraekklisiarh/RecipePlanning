namespace RecipePlanning.Core.Entities;

/// <summary>
///     Потребность пациента в конкретном препарате
/// </summary>
public class PatientMedicationNeed
{
    /// <summary>
    ///     Уникальный идентификатор потребности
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
    ///     Потребность в день
    /// </summary>
    public decimal DailyNeed { get; set; }

    /// <summary>
    ///     Тип потребности
    /// </summary>
    public NeedType NeedType { get; set; }

    /// <summary>
    ///     Интервал в днях (если не ежедневно)
    /// </summary>
    public int? DaysInterval { get; set; }

    /// <summary>
    ///     Дата создания записи
    /// </summary>
    public DateTime CreatedAt { get; private init; }

    /// <summary>
    ///     Пациент
    /// </summary>
    public Patient Patient { get; private init; } = null!;

    /// <summary>
    ///     Препарат
    /// </summary>
    public Medication Medication { get; private init; } = null!;

    /// <summary>
    ///     Конструктор для создания потребности пациента в препарате
    /// </summary>
    /// <param name="patientId">Идентификатор пациента</param>
    /// <param name="medicationId">Идентификатор препарата</param>
    /// <param name="dailyNeed">Потребность в день</param>
    /// <param name="needType">Тип потребности</param>
    /// <param name="daysInterval">Интервал в днях (если не ежедневно)</param>
    public PatientMedicationNeed(
        Guid patientId,
        Guid medicationId,
        decimal dailyNeed,
        NeedType needType,
        int? daysInterval = null)
    {
        Id = Guid.NewGuid();
        PatientId = patientId;
        MedicationId = medicationId;
        DailyNeed = dailyNeed;
        NeedType = needType;
        DaysInterval = daysInterval;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    ///     Конструктор для Entity Framework
    /// </summary>
    private PatientMedicationNeed()
    {
    }
}