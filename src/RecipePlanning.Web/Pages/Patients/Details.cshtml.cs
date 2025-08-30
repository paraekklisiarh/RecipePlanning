namespace RecipePlanning.Web.Pages.Patients;

public class DetailsModel(
    IPatientService patientService,
    IPatientMedicationNeedService needService,
    IMedicationService medicationService,
    ILogger<DetailsModel> logger)
    : PageModel
{
    public PatientDto? Patient { get; set; }
    public List<MedicationDto> AvailableMedications { get; set; } = [];

    [BindProperty] public CreatePatientMedicationNeedDto CreateNeedDto { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        try
        {
            Patient = await patientService.GetPatientByIdAsync(id);

            if (Patient == null)
            {
                return NotFound();
            }

            // Получаем доступные препараты для добавления потребностей
            PaginatedResultDto<MedicationDto> medicationsResult = await medicationService.SearchMedicationsAsync(
                new MedicationSearchDto
                {
                    PageSize = 1000,
                });
            AvailableMedications = medicationsResult.Items;

            return Page();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при загрузке деталей пациента {PatientId}", id);

            return NotFound();
        }
    }

    /// <summary>
    ///     Создание потребности пациента в препарате
    /// </summary>
    public async Task<IActionResult> OnPostCreateNeedAsync(Guid id)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Проверьте правильность введенных данных";

                return RedirectToPage(new
                {
                    id,
                });
            }

            // Устанавливаем ID пациента из URL
            CreateNeedDto.PatientId = id;

            await needService.CreatePatientNeedAsync(CreateNeedDto);

            TempData["SuccessMessage"] = "Потребность успешно добавлена";

            return RedirectToPage(new
            {
                id,
            });
        }
        catch (ArgumentException ex)
        {
            TempData["ErrorMessage"] = ex.Message;

            return RedirectToPage(new
            {
                id,
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при создании потребности для пациента {PatientId}", id);
            TempData["ErrorMessage"] = "Произошла ошибка при создании потребности";

            return RedirectToPage(new
            {
                id,
            });
        }
    }
}