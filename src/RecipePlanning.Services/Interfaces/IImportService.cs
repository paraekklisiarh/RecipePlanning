namespace RecipePlanning.Services.Interfaces;

/// <summary>
///     Сервис для работы с импортом данных
/// </summary>
public interface IImportService
{
    /// <summary>
    ///     Импортировать данные из XML файла
    /// </summary>
    Task<ImportResultDto> ImportXmlAsync(Stream xmlStream);

    /// <summary>
    ///     Получить статистику импорта
    /// </summary>
    Task<ImportStatisticsDto> GetImportStatisticsAsync();

    /// <summary>
    ///     Проверить структуру XML файла без импорта
    /// </summary>
    Task<ImportResultDto> ValidateXmlAsync(Stream xmlStream);
}