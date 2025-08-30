namespace RecipePlanning.Web.Pages;

public class IndexModel(IImportService importService, IPatientService patientService, IMedicationService medicationService)
    : PageModel
{
    private readonly IPatientService _patientService = patientService;
    private readonly IMedicationService _medicationService = medicationService;

    public DashboardStatistics Statistics { get; set; } = new();

    public async Task OnGetAsync()
    {
        try
        {
            // Получаем статистику импорта
            ImportStatisticsDto importStats = await importService.GetImportStatisticsAsync();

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