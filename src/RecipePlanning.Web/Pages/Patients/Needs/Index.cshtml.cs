namespace RecipePlanning.Web.Pages.Patients.Needs;

public class IndexModel(
    IPatientService patientService,
    IPatientMedicationNeedService needService,
    IMedicationService medicationService,
    ILogger<IndexModel> logger)
    : PageModel
{
    public PatientDto? Patient { get; set; }
    public List<PatientMedicationNeedDto> PatientNeeds { get; set; } = [];
    public List<MedicationDto> AvailableMedications { get; set; } = [];

    [BindProperty] public CreatePatientMedicationNeedDto CreateNeedDto { get; set; } = new();

    [BindProperty] public UpdatePatientMedicationNeedDto UpdateNeedDto { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(Guid patientId)
    {
        try
        {
            // Получаем информацию о пациенте
            Patient = await patientService.GetPatientByIdAsync(patientId);

            if (Patient == null)
            {
                return NotFound();
            }

            // Получаем потребности пациента
            List<PatientMedicationNeedDto> needsResult = await needService.GetPatientNeedsAsync(patientId);
            PatientNeeds = needsResult;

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
            logger.LogError(ex, "Ошибка при загрузке страницы потребностей пациента {PatientId}", patientId);

            return NotFound();
        }
    }

    /// <summary>
    ///     Создание потребности пациента в препарате
    /// </summary>
    public async Task<IActionResult> OnPostCreateNeedAsync(Guid patientId)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Проверьте правильность введенных данных";

                return RedirectToPage(new
                {
                    patientId,
                });
            }

            // Устанавливаем ID пациента из URL
            CreateNeedDto.PatientId = patientId;

            await needService.CreatePatientNeedAsync(CreateNeedDto);

            TempData["SuccessMessage"] = "Потребность успешно добавлена";

            return RedirectToPage(new
            {
                patientId,
            });
        }
        catch (ArgumentException ex)
        {
            TempData["ErrorMessage"] = ex.Message;

            return RedirectToPage(new
            {
                patientId,
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при создании потребности для пациента {PatientId}", patientId);
            TempData["ErrorMessage"] = "Произошла ошибка при создании потребности";

            return RedirectToPage(new
            {
                patientId,
            });
        }
    }

    /// <summary>
    ///     Обновление потребности пациента в препарате
    /// </summary>
    public async Task<IActionResult> OnPostUpdateNeedAsync(Guid patientId, Guid needId)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Проверьте правильность введенных данных";

                return RedirectToPage(new
                {
                    patientId,
                });
            }

            PatientMedicationNeedDto? result = await needService.UpdatePatientNeedAsync(patientId, needId, UpdateNeedDto);

            if (result == null)
            {
                TempData["ErrorMessage"] = "Потребность не найдена";

                return RedirectToPage(new
                {
                    patientId,
                });
            }

            TempData["SuccessMessage"] = "Потребность успешно обновлена";

            return RedirectToPage(new
            {
                patientId,
            });
        }
        catch (ArgumentException ex)
        {
            TempData["ErrorMessage"] = ex.Message;

            return RedirectToPage(new
            {
                patientId,
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при обновлении потребности {NeedId} для пациента {PatientId}", needId, patientId);
            TempData["ErrorMessage"] = "Произошла ошибка при обновлении потребности";

            return RedirectToPage(new
            {
                patientId,
            });
        }
    }

    /// <summary>
    ///     Удаление потребности пациента в препарате
    /// </summary>
    public async Task<IActionResult> OnPostDeleteNeedAsync(Guid patientId, Guid needId)
    {
        try
        {
            bool success = await needService.DeletePatientNeedAsync(patientId, needId);

            if (!success)
            {
                TempData["ErrorMessage"] = "Потребность не найдена";

                return RedirectToPage(new
                {
                    patientId,
                });
            }

            TempData["SuccessMessage"] = "Потребность успешно удалена";

            return RedirectToPage(new
            {
                patientId,
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при удалении потребности {NeedId} для пациента {PatientId}", needId, patientId);
            TempData["ErrorMessage"] = "Произошла ошибка при удалении потребности";

            return RedirectToPage(new
            {
                patientId,
            });
        }
    }
}