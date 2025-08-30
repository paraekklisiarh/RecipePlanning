using RecipePlanning.Core.Entities;

namespace RecipePlanning.Core.DTOs;

/// <summary>
///     DTO для создания потребности пациента в препарате
/// </summary>
public record CreatePatientMedicationNeedDto
{
    /// <summary>
    ///     Идентификатор пациента
    /// </summary>
    public required Guid PatientId { get; init; }

    /// <summary>
    ///     Идентификатор препарата
    /// </summary>
    public required Guid MedicationId { get; init; }

    /// <summary>
    ///     Потребность в день
    /// </summary>
    public required decimal DailyNeed { get; init; }

    /// <summary>
    ///     Тип потребности
    /// </summary>
    public required NeedType NeedType { get; init; }

    /// <summary>
    ///     Интервал в днях (если не ежедневно)
    /// </summary>
    public int? DaysInterval { get; init; }
}

/// <summary>
///     DTO для обновления потребности пациента в препарате
/// </summary>
public record UpdatePatientMedicationNeedDto
{
    /// <summary>
    ///     Потребность в день
    /// </summary>
    public required decimal DailyNeed { get; init; }

    /// <summary>
    ///     Тип потребности
    /// </summary>
    public required NeedType NeedType { get; init; }

    /// <summary>
    ///     Интервал в днях (если не ежедневно)
    /// </summary>
    public int? DaysInterval { get; init; }
}

/// <summary>
///     DTO для отображения потребности пациента в препарате
/// </summary>
public record PatientMedicationNeedDto
{
    /// <summary>
    ///     Уникальный идентификатор потребности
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
    ///     Потребность в день
    /// </summary>
    public required decimal DailyNeed { get; init; }

    /// <summary>
    ///     Тип потребности
    /// </summary>
    public required NeedType NeedType { get; init; }

    /// <summary>
    ///     Интервал в днях (если не ежедневно)
    /// </summary>
    public int? DaysInterval { get; init; }

    /// <summary>
    ///     Дата создания записи
    /// </summary>
    public required DateTime CreatedAt { get; init; }

    /// <summary>
    ///     Пациент
    /// </summary>
    public required PatientDto Patient { get; init; }

    /// <summary>
    ///     Препарат
    /// </summary>
    public required MedicationDto Medication { get; init; }
}