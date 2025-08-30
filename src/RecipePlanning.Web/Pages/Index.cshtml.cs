namespace RecipePlanning.Web.Pages;

public class IndexModel : PageModel
{
    private readonly IImportService _importService;
    private readonly IPatientService _patientService;
    private readonly IMedicationService _medicationService;

    public DashboardStatistics Statistics { get; set; } = new();

    public IndexModel(IImportService importService, IPatientService patientService, IMedicationService medicationService)
    {
        _importService = importService;
        _patientService = patientService;
        _medicationService = medicationService;
    }

    public async Task OnGetAsync()
    {
        try
        {
            // Получаем статистику импорта
            ImportStatisticsDto importStats = await _importService.GetImportStatisticsAsync();

            Statistics = new DashboardStatistics
            {
                PatientsCount = importStats.UniquePatients,
                MedicationsCount = importStats.UniqueMedications,
                PrescriptionsCount = importStats.ActivePrescriptions,
            };
        }
        catch (Exception)
        {
            // В случае ошибки показываем пустую статистику
            Statistics = new DashboardStatistics();
        }
    }
}

public class DashboardStatistics
{
    public int PatientsCount { get; set; }
    public int MedicationsCount { get; set; }
    public int PrescriptionsCount { get; set; }
}