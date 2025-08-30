namespace RecipePlanning.Web.Pages.Patients;

public class DetailsModel : PageModel
{
    private readonly IPatientService _patientService;

    public PatientDto? Patient { get; set; }

    public DetailsModel(IPatientService patientService)
    {
        _patientService = patientService;
    }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        try
        {
            Patient = await _patientService.GetPatientByIdAsync(id);

            if (Patient == null)
            {
                return NotFound();
            }

            return Page();
        }
        catch (Exception)
        {
            return NotFound();
        }
    }
}