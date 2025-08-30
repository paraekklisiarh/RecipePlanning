namespace RecipePlanning.Web.Pages.Patients;

public class IndexModel(IPatientService patientService, ILogger<IndexModel> logger) : PageModel
{
    [BindProperty(SupportsGet = true)] public PatientSearchDto SearchDto { get; set; } = new();

    public List<PatientDto> Patients { get; set; } = [];
    public PaginationDto Pagination { get; set; } = new();

    public async Task OnGetAsync()
    {
        try
        {
            PaginatedResultDto<PatientDto> result = await patientService.SearchPatientsAsync(SearchDto);
            Patients = result.Items;
            Pagination = result.Pagination;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при загрузке списка пациентов");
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
            logger.LogInformation("Удаление пациента {PatientId}", id);

            await patientService.DeletePatientAsync(id);

            logger.LogInformation("Пациент {PatientId} успешно удален", id);

            TempData["SuccessMessage"] = "Пациент успешно удален";

            return RedirectToPage();
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning("Ошибка при удалении пациента {PatientId}: {Message}", id, ex.Message);
            TempData["ErrorMessage"] = ex.Message;

            return RedirectToPage();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при удалении пациента {PatientId}", id);
            TempData["ErrorMessage"] = "Произошла ошибка при удалении пациента";

            return RedirectToPage();
        }
    }
}