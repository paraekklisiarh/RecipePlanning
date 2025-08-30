namespace RecipePlanning.Web.Controllers.Api;

/// <summary>
///     API контроллер для работы с рецептами пациентов
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class PatientPrescriptionsController(IPatientService patientService, ILogger<PatientPrescriptionsController> logger)
    : ControllerBase
{
    /// <summary>
    ///     Получить рецепты пациента
    /// </summary>
    [HttpGet("{patientId:guid}")]
    public async Task<ActionResult<ApiResultDto<List<PrescriptionDto>>>> GetPatientPrescriptions(Guid patientId)
    {
        try
        {
            logger.LogInformation("Получение рецептов пациента {PatientId}", patientId);

            var prescriptions = await patientService.GetPatientPrescriptionsAsync(patientId);

            return Ok(ApiResultDto<List<PrescriptionDto>>.SuccessResult(prescriptions));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при получении рецептов пациента {PatientId}", patientId);

            return StatusCode(500,
                ApiResultDto<List<PrescriptionDto>>.ErrorResult(
                    "Внутренняя ошибка сервера при получении рецептов пациента"));
        }
    }
}
