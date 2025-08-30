namespace RecipePlanning.Core.DTOs;

/// <summary>
///     Общий результат API операции
/// </summary>
/// <typeparam name="T">Тип данных</typeparam>
public record ApiResultDto<T>
{
    /// <summary>
    ///     Успешность операции
    /// </summary>
    public required bool Success { get; init; }

    /// <summary>
    ///     Данные результата
    /// </summary>
    public T? Data { get; init; }

    /// <summary>
    ///     Сообщение
    /// </summary>
    public string? Message { get; init; }

    /// <summary>
    ///     Список ошибок
    /// </summary>
    public List<string> Errors { get; init; } = [];

    /// <summary>
    ///     Создает успешный результат
    /// </summary>
    public static ApiResultDto<T> SuccessResult(T data, string? message = null) =>
        new()
        {
            Success = true,
            Data = data,
            Message = message,
        };

    /// <summary>
    ///     Создает неуспешный результат
    /// </summary>
    public static ApiResultDto<T> ErrorResult(string message, List<string>? errors = null) =>
        new()
        {
            Success = false,
            Message = message,
            Errors = errors ?? [],
        };
}

/// <summary>
///     Общий результат API операции без данных
/// </summary>
public record ApiResultDto
{
    /// <summary>
    ///     Успешность операции
    /// </summary>
    public required bool Success { get; init; }

    /// <summary>
    ///     Сообщение
    /// </summary>
    public string? Message { get; init; }

    /// <summary>
    ///     Список ошибок
    /// </summary>
    public List<string> Errors { get; init; } = [];

    /// <summary>
    ///     Создает успешный результат
    /// </summary>
    public static ApiResultDto SuccessResult(string? message = null) =>
        new()
        {
            Success = true,
            Message = message,
        };

    /// <summary>
    ///     Создает неуспешный результат
    /// </summary>
    public static ApiResultDto ErrorResult(string message, List<string>? errors = null) =>
        new()
        {
            Success = false,
            Message = message,
            Errors = errors ?? [],
        };
}

/// <summary>
///     DTO для пагинации
/// </summary>
public record PaginationDto
{
    /// <summary>
    ///     Номер страницы
    /// </summary>
    public int Page { get; init; } = 1;

    /// <summary>
    ///     Размер страницы
    /// </summary>
    public int PageSize { get; init; } = 20;

    /// <summary>
    ///     Общее количество записей
    /// </summary>
    public int TotalCount { get; init; }

    /// <summary>
    ///     Общее количество страниц
    /// </summary>
    public int TotalPages { get; init; }

    /// <summary>
    ///     Есть ли следующая страница
    /// </summary>
    public bool HasNextPage { get; init; }

    /// <summary>
    ///     Есть ли предыдущая страница
    /// </summary>
    public bool HasPreviousPage { get; init; }
}

/// <summary>
///     DTO для результата с пагинацией
/// </summary>
/// <typeparam name="T">Тип данных</typeparam>
public record PaginatedResultDto<T>
{
    /// <summary>
    ///     Список данных
    /// </summary>
    public required List<T> Items { get; init; }

    /// <summary>
    ///     Информация о пагинации
    /// </summary>
    public required PaginationDto Pagination { get; init; }
}