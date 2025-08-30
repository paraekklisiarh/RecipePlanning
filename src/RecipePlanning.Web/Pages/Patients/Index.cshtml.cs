namespace RecipePlanning.Web.Pages.Patients;

public class IndexModel : PageModel
{
    private readonly IPatientService _patientService;
    private readonly ILogger<IndexModel> _logger;

    [BindProperty(SupportsGet = true)] public PatientSearchDto SearchDto { get; set; } = new();

    public List<PatientDto> Patients { get; set; } = [];
    public PaginationDto Pagination { get; set; } = new();

    public IndexModel(IPatientService patientService, ILogger<IndexModel> logger)
    {
        _patientService = patientService;
        _logger = logger;
    }

    public async Task OnGetAsync()
    {
        try
        {
            PaginatedResultDto<PatientDto> result = await _patientService.SearchPatientsAsync(SearchDto);
            Patients = result.Items;
            Pagination = result.Pagination;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при загрузке списка пациентов");
            // В случае ошибки показываем пустой список
            Patients = [];
            Pagination = new PaginationDto();
        }
    }

    /// <summary>
    ///     Удаление пациента
    /// </summary>
    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        try
        {
            _logger.LogInformation("Удаление пациента {PatientId}", id);

            await _patientService.DeletePatientAsync(id);

            _logger.LogInformation("Пациент {PatientId} успешно удален", id);

            TempData["SuccessMessage"] = "Пациент успешно удален";

            return RedirectToPage();
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Ошибка при удалении пациента {PatientId}: {Message}", id, ex.Message);
            TempData["ErrorMessage"] = ex.Message;

            return RedirectToPage();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении пациента {PatientId}", id);
            TempData["ErrorMessage"] = "Произошла ошибка при удалении пациента";

            return RedirectToPage();
        }
    }
}