namespace RecipePlanning.Core.DTOs;

/// <summary>
///     DTO для создания пациента
/// </summary>
public record CreatePatientDto
{
    /// <summary>
    ///     ФИО пациента
    /// </summary>
    public required string FullName { get; init; }

    /// <summary>
    ///     Номер карты пациента
    /// </summary>
    public required string CardNumber { get; init; }
}

/// <summary>
///     DTO для отображения пациента
/// </summary>
public record PatientDto
{
    /// <summary>
    ///     Уникальный идентификатор пациента
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    ///     ФИО пациента
    /// </summary>
    public required string FullName { get; init; }

    /// <summary>
    ///     Номер карты пациента
    /// </summary>
    public required string CardNumber { get; init; }

    /// <summary>
    ///     Количество рецептов пациента
    /// </summary>
    public int PrescriptionsCount { get; init; }

    /// <summary>
    ///     Количество потребностей в препаратах
    /// </summary>
    public int MedicationNeedsCount { get; init; }

    /// <summary>
    ///     Льготы пациента
    /// </summary>
    public required List<PatientPrivilegeDto> Privileges { get; init; }
}

/// <summary>
///     DTO для льготы пациента
/// </summary>
public record PatientPrivilegeDto
{
    /// <summary>
    ///     Тип льготы (Федеральная/Региональная)
    /// </summary>
    public required string PrivilegeType { get; init; }

    /// <summary>
    ///     Коды льгот
    /// </summary>
    public required List<PatientPrivilegeCodeDto> PrivilegeCodes { get; init; }
}

/// <summary>
///     DTO для кода льготы пациента
/// </summary>
public record PatientPrivilegeCodeDto
{
    /// <summary>
    ///     Код категории льготы
    /// </summary>
    public required string CategoryCode { get; init; }

    /// <summary>
    ///     Препараты в данной льготе
    /// </summary>
    public required List<PatientMedicationInPrivilegeDto> Medications { get; init; }
}

/// <summary>
///     DTO для препарата в льготе пациента
/// </summary>
public record PatientMedicationInPrivilegeDto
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
    ///     Дата окончания обеспеченности
    /// </summary>
    public DateTime? CoverageEndDate { get; init; }

    /// <summary>
    ///     Статус обеспеченности
    /// </summary>
    public CoverageStatus Status { get; init; }
}

/// <summary>
///     DTO для поиска пациентов
/// </summary>
public record PatientSearchDto
{
    /// <summary>
    ///     Поисковый запрос (ФИО или номер карты)
    /// </summary>
    public string? SearchTerm { get; init; }

    /// <summary>
    ///     Номер страницы
    /// </summary>
    public int Page { get; init; } = 1;

    /// <summary>
    ///     Размер страницы
    /// </summary>
    public int PageSize { get; init; } = 20;
}

/// <summary>
///     DTO для результата поиска пациентов
/// </summary>
public record PatientSearchResultDto
{
    /// <summary>
    ///     Список пациентов
    /// </summary>
    public required List<PatientDto> Patients { get; init; }

    /// <summary>
    ///     Общее количество пациентов
    /// </summary>
    public int TotalCount { get; init; }

    /// <summary>
    ///     Номер текущей страницы
    /// </summary>
    public int CurrentPage { get; init; }

    /// <summary>
    ///     Общее количество страниц
    /// </summary>
    public int TotalPages { get; init; }
}