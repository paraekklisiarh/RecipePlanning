namespace RecipePlanning.Web.Pages.Coverage;

public class PatientModel : PageModel
{
    private readonly IPatientService _patientService;
    private readonly ILogger<PatientModel> _logger;

    public PatientDto? Patient { get; set; }

    public PatientModel(IPatientService patientService, ILogger<PatientModel> logger)
    {
        _patientService = patientService;
        _logger = logger;
    }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        try
        {
            _logger.LogInformation("Загрузка обеспеченности пациента {PatientId}", id);

            Patient = await _patientService.GetPatientByIdAsync(id);

            if (Patient == null)
            {
                _logger.LogWarning("Пациент с ID {PatientId} не найден", id);

                return NotFound();
            }

            _logger.LogInformation("Обеспеченность пациента {PatientId} успешно загружена", id);

            return Page();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при загрузке обеспеченности пациента {PatientId}", id);

            return NotFound();
        }
    }
}