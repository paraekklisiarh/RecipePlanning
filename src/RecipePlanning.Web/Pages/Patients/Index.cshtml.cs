namespace RecipePlanning.Web.Pages.Patients;

public class IndexModel : PageModel
{
    private readonly IPatientService _patientService;

    [BindProperty(SupportsGet = true)] public PatientSearchDto SearchDto { get; set; } = new();

    public List<PatientDto> Patients { get; set; } = [];
    public PaginationDto Pagination { get; set; } = new();

    public IndexModel(IPatientService patientService)
    {
        _patientService = patientService;
    }

    public async Task OnGetAsync()
    {
        try
        {
            var result = await _patientService.SearchPatientsAsync(SearchDto);
            Patients = result.Items;
            Pagination = result.Pagination;
        }
        catch (Exception)
        {
            // В случае ошибки показываем пустой список
            Patients = [];
            Pagination = new PaginationDto();
        }
    }
}