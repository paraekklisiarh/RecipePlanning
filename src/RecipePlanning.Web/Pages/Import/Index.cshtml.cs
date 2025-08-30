namespace RecipePlanning.Web.Pages.Import;

public class IndexModel : PageModel
{
    private readonly IImportService _importService;

    public ImportResultDto? ImportResult { get; set; }
    public ImportStatisticsDto? Statistics { get; set; }

    public IndexModel(IImportService importService)
    {
        _importService = importService;
    }

    public async Task OnGetAsync()
    {
        try
        {
            Statistics = await _importService.GetImportStatisticsAsync();
        }
        catch (Exception)
        {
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
            await using var stream = xmlFile.OpenReadStream();

            if (validateOnly)
            {
                ImportResult = await _importService.ValidateXmlAsync(stream);
                TempData["SuccessMessage"] = "Валидация завершена";
            }
            else
            {
                ImportResult = await _importService.ImportXmlAsync(stream);

                if (ImportResult.Success)
                {
                    TempData["SuccessMessage"] = $"Импорт завершен успешно. Обработано {ImportResult.ProcessedCount} записей";
                }
                else
                {
                    TempData["ErrorMessage"] = $"Ошибка импорта: {ImportResult.Message}";
                }
            }

            // Обновляем статистику
            Statistics = await _importService.GetImportStatisticsAsync();
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Произошла ошибка: {ex.Message}";
        }

        return Page();
    }
}