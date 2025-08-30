namespace RecipePlanning.Web.Pages.Coverage;

public class IndexModel : PageModel
{
    private readonly IPatientService _patientService;
    private readonly ICoverageService _coverageService;
    private readonly ILogger<IndexModel> _logger;

    public List<PatientDto> Patients { get; set; } = new();
    public PatientDto? SelectedPatient { get; set; }
    public PatientSearchDto SearchDto { get; set; } = new();

    public IndexModel(
        IPatientService patientService,
        ICoverageService coverageService,
        ILogger<IndexModel> logger)
    {
        _patientService = patientService;
        _coverageService = coverageService;
        _logger = logger;
    }

    public async Task OnGetAsync(string? searchTerm, Guid? patientId)
    {
        SearchDto = new PatientSearchDto
        {
            SearchTerm = searchTerm ?? string.Empty,
            Page = 1,
            PageSize = 10,
        };

        try
        {
            // Если указан ID пациента, получаем его детали
            if (patientId.HasValue)
            {
                SelectedPatient = await _patientService.GetPatientByIdAsync(patientId.Value);
            }

            // Если есть поисковый запрос, ищем пациентов
            if (!string.IsNullOrEmpty(searchTerm))
            {
                PaginatedResultDto<PatientDto> result = await _patientService.SearchPatientsAsync(SearchDto);
                Patients = result.Items.ToList();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при загрузке страницы обеспеченности");
            // В случае ошибки показываем пустой список
            Patients = new List<PatientDto>();
        }
    }

    /// <summary>
    ///     Расчет обеспеченности для всех пациентов
    /// </summary>
    public async Task<IActionResult> OnPostCalculateAllCoverageAsync()
    {
        try
        {
            _logger.LogInformation("Начат расчет обеспеченности для всех пациентов");

            await _coverageService.CalculateCoverageForAllPatientsAsync();

            _logger.LogInformation("Расчет обеспеченности для всех пациентов завершен успешно");

            TempData["SuccessMessage"] = "Расчет обеспеченности для всех пациентов завершен успешно";

            return RedirectToPage();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при расчете обеспеченности для всех пациентов");
            TempData["ErrorMessage"] = "Произошла ошибка при расчете обеспеченности";

            return RedirectToPage();
        }
    }
}