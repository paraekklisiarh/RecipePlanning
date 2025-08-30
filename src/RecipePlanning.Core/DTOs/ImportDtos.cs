namespace RecipePlanning.Core.DTOs;

/// <summary>
///     Результат импорта XML
/// </summary>
public record ImportResultDto
{
    /// <summary>
    ///     Успешность импорта
    /// </summary>
    public required bool Success { get; set; }

    /// <summary>
    ///     Сообщение о результате
    /// </summary>
    public required string Message { get; set; }

    /// <summary>
    ///     Количество обработанных записей
    /// </summary>
    public int ProcessedCount { get; set; }

    /// <summary>
    ///     Количество созданных записей
    /// </summary>
    public int CreatedCount { get; set; }

    /// <summary>
    ///     Количество обновленных записей
    /// </summary>
    public int UpdatedCount { get; init; }

    /// <summary>
    ///     Количество пропущенных записей
    /// </summary>
    public int SkippedCount { get; set; }

    /// <summary>
    ///     Список ошибок
    /// </summary>
    public List<ImportErrorDto> Errors { get; init; } = [];

    /// <summary>
    ///     Время выполнения импорта
    /// </summary>
    public TimeSpan ExecutionTime { get; set; }
}

/// <summary>
///     Ошибка импорта
/// </summary>
public record ImportErrorDto
{
    /// <summary>
    ///     Номер строки в XML
    /// </summary>
    public int RowNumber { get; init; }

    /// <summary>
    ///     Тип ошибки
    /// </summary>
    public required string ErrorType { get; init; }

    /// <summary>
    ///     Сообщение об ошибке
    /// </summary>
    public required string Message { get; init; }

    /// <summary>
    ///     Дополнительные данные
    /// </summary>
    public string? Details { get; init; }
}

/// <summary>
///     Статистика импорта
/// </summary>
public record ImportStatisticsDto
{
    /// <summary>
    ///     Общее количество записей в файле
    /// </summary>
    public int TotalRecords { get; init; }

    /// <summary>
    ///     Количество активных рецептов
    /// </summary>
    public int ActivePrescriptions { get; set; }

    /// <summary>
    ///     Количество выданных препаратов
    /// </summary>
    public int RealisedPrescriptions { get; set; }
    
    /// <summary>
    ///     Количество уникальных пациентов
    /// </summary>
    public int UniquePatients { get; set; }

    /// <summary>
    ///     Количество уникальных препаратов
    /// </summary>
    public int UniqueMedications { get; set; }

    /// <summary>
    ///     Количество уникальных врачей
    /// </summary>
    public int UniqueDoctors { get; set; }

    /// <summary>
    ///     Количество уникальных льгот
    /// </summary>
    public int UniquePrivileges { get; set; }
}