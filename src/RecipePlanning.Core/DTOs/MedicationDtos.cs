namespace RecipePlanning.Core.DTOs;

/// <summary>
///     DTO для отображения препарата
/// </summary>
public record MedicationDto
{
    /// <summary>
    ///     Уникальный идентификатор препарата
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    ///     Наименование препарата
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    ///     Дозировка
    /// </summary>
    public required string Dose { get; init; }

    /// <summary>
    ///     Лекарственная форма
    /// </summary>
    public required string DosageForm { get; init; }

    /// <summary>
    ///     Количество рецептов с данным препаратом
    /// </summary>
    public int PrescriptionsCount { get; init; }
}

/// <summary>
///     DTO для поиска препаратов
/// </summary>
public record MedicationSearchDto
{
    /// <summary>
    ///     Поисковый запрос (название препарата)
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
///     DTO для результата поиска препаратов
/// </summary>
public record MedicationSearchResultDto
{
    /// <summary>
    ///     Список препаратов
    /// </summary>
    public required List<MedicationDto> Medications { get; init; }

    /// <summary>
    ///     Общее количество препаратов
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