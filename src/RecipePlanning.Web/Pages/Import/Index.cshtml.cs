namespace RecipePlanning.Web.Pages.Import;

public class IndexModel : PageModel
{
    private readonly IImportService _importService;
    private readonly ILogger<IndexModel> _logger;

    public ImportResultDto? ImportResult { get; set; }
    public ImportStatisticsDto? Statistics { get; set; }

    public IndexModel(IImportService importService, ILogger<IndexModel> logger)
    {
        _importService = importService;
        _logger = logger;
    }

    public async Task OnGetAsync()
    {
        try
        {
            Statistics = await _importService.GetImportStatisticsAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при загрузке статистики импорта");
            // В случае ошибки показываем пустую статистику
            Statistics = new ImportStatisticsDto();
        }
    }

    public async Task<IActionResult> OnPostAsync(IFormFile xmlFile, bool validateOnly = false)
    {
        if (xmlFile == null || xmlFile.Length == 0)
        {
            TempData["ErrorMessage"] = "Файл не выбран";

            return RedirectToPage();
        }

        if (xmlFile.Length > 100 * 1024 * 1024) // 100 МБ
        {
            TempData["ErrorMessage"] = "Файл слишком большой. Максимальный размер: 100 МБ";

            return RedirectToPage();
        }

        if (!xmlFile.FileName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
        {
            TempData["ErrorMessage"] = "Поддерживаются только XML файлы";

            return RedirectToPage();
        }

        try
        {
            _logger.LogInformation("Начало импорта файла {FileName}, validateOnly: {ValidateOnly}", xmlFile.FileName, validateOnly);

            await using Stream stream = xmlFile.OpenReadStream();

            if (validateOnly)
            {
                ImportResult = await _importService.ValidateXmlAsync(stream);
                TempData["SuccessMessage"] = "Валидация завершена";
                _logger.LogInformation("Валидация файла {FileName} завершена", xmlFile.FileName);
            }
            else
            {
                ImportResult = await _importService.ImportXmlAsync(stream);

                if (ImportResult.Success)
                {
                    TempData["SuccessMessage"] = $"Импорт завершен успешно. Обработано {ImportResult.ProcessedCount} записей";
                    _logger.LogInformation("Импорт файла {FileName} завершен успешно. Обработано {ProcessedCount} записей",
                        xmlFile.FileName,
                        ImportResult.ProcessedCount);
                }
                else
                {
                    TempData["ErrorMessage"] = $"Ошибка импорта: {ImportResult.Message}";
                    _logger.LogWarning("Ошибка импорта файла {FileName}: {Message}", xmlFile.FileName, ImportResult.Message);
                }
            }

            // Обновляем статистику
            Statistics = await _importService.GetImportStatisticsAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при импорте файла {FileName}", xmlFile.FileName);
            TempData["ErrorMessage"] = $"Произошла ошибка: {ex.Message}";
        }

        return Page();
    }

    /// <summary>
    ///     Очистка формы импорта
    /// </summary>
    public IActionResult OnPostClearForm()
    {
        _logger.LogInformation("Очистка формы импорта");

        // Очищаем результаты импорта
        ImportResult = null;

        TempData["SuccessMessage"] = "Форма очищена";

        return RedirectToPage();
    }
}