namespace RecipePlanning.Web.Pages.Patients.Needs;

public class IndexModel : PageModel
{
    private readonly IPatientService _patientService;
    private readonly IPatientMedicationNeedService _needService;
    private readonly IMedicationService _medicationService;

    public PatientDto? Patient { get; set; }
    public List<PatientMedicationNeedDto> PatientNeeds { get; set; } = [];
    public List<MedicationDto> AvailableMedications { get; set; } = [];

    public IndexModel(IPatientService patientService, IPatientMedicationNeedService needService, IMedicationService medicationService)
    {
        _patientService = patientService;
        _needService = needService;
        _medicationService = medicationService;
    }

    public async Task<IActionResult> OnGetAsync(Guid patientId)
    {
        try
        {
            // Получаем информацию о пациенте
            Patient = await _patientService.GetPatientByIdAsync(patientId);

            if (Patient == null)
            {
                return NotFound();
            }

            // Получаем потребности пациента
            var needsResult = await _needService.GetPatientNeedsAsync(patientId);
            PatientNeeds = needsResult;

            // Получаем доступные препараты для добавления потребностей
            var medicationsResult = await _medicationService.SearchMedicationsAsync(new MedicationSearchDto
            {
                PageSize = 1000,
            });
            AvailableMedications = medicationsResult.Items;

            return Page();
        }
        catch (Exception)
        {
            return NotFound();
        }
    }
}