namespace RecipePlanning.Core.DTOs;

/// <summary>
///     DTO для отображения рецепта
/// </summary>
public record PrescriptionDto
{
    /// <summary>
    ///     Уникальный идентификатор рецепта
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    ///     Номер рецепта
    /// </summary>
    public required string PrescriptionNumber { get; init; }

    /// <summary>
    ///     Дата выдачи рецепта
    /// </summary>
    public required DateTime PrescriptionDate { get; init; }

    /// <summary>
    ///     Срок действия рецепта
    /// </summary>
    public required int ExpirationPeriod { get; init; }

    /// <summary>
    ///     Признак выдачи препарата
    /// </summary>
    public required bool IsRealised { get; init; }

    /// <summary>
    ///     Дата выдачи препарата в аптеке
    /// </summary>
    public DateTime? ReleaseDate { get; init; }

    /// <summary>
    ///     Признак отмены рецепта
    /// </summary>
    public required bool IsRevoked { get; init; }

    /// <summary>
    ///     Признак удаления рецепта
    /// </summary>
    public required bool IsDeleted { get; init; }

    /// <summary>
    ///     Количество единиц препарата
    /// </summary>
    public required decimal PackCount { get; init; }

    /// <summary>
    ///     Количество упаковок
    /// </summary>
    public required int PackNumber { get; init; }

    /// <summary>
    ///     Пациент
    /// </summary>
    public required PatientDto Patient { get; init; }

    /// <summary>
    ///     Препарат
    /// </summary>
    public required MedicationDto Medication { get; init; }

    /// <summary>
    ///     Врач
    /// </summary>
    public required DoctorDto Doctor { get; init; }

    /// <summary>
    ///     Льгота
    /// </summary>
    public required PrivilegeDto Privilege { get; init; }
}

/// <summary>
///     DTO для отображения врача
/// </summary>
public record DoctorDto
{
    /// <summary>
    ///     Уникальный идентификатор врача
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    ///     ФИО врача
    /// </summary>
    public required string FullName { get; init; }
}

/// <summary>
///     DTO для отображения льготы
/// </summary>
public record PrivilegeDto
{
    /// <summary>
    ///     Уникальный идентификатор льготы
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    ///     Тип льготы
    /// </summary>
    public required string PrivilegeType { get; init; }

    /// <summary>
    ///     Код категории льготы
    /// </summary>
    public required string CategoryCode { get; init; }
}