namespace RecipePlanning.Web.Pages.Coverage;

public class IndexModel : PageModel
{
    private readonly IPatientService _patientService;
    private readonly ICoverageService _coverageService;

    public List<PatientDto> Patients { get; set; } = new();
    public PatientDto? SelectedPatient { get; set; }
    public PatientSearchDto SearchDto { get; set; } = new();

    public IndexModel(IPatientService patientService, ICoverageService coverageService)
    {
        _patientService = patientService;
        _coverageService = coverageService;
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
        catch (Exception)
        {
            // В случае ошибки показываем пустой список
            Patients = new List<PatientDto>();
        }
    }
}