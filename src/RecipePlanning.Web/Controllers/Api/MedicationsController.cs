namespace RecipePlanning.Web.Controllers.Api;

/// <summary>
///     API контроллер для работы с препаратами
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class MedicationsController(IMedicationService medicationService, ILogger<MedicationsController> logger)
    : ControllerBase
{
    /// <summary>
    ///     Получить список препаратов с поиском и пагинацией
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResultDto<PaginatedResultDto<MedicationDto>>>> GetMedications(
        [FromQuery] MedicationSearchDto searchDto)
    {
        try
        {
            PaginatedResultDto<MedicationDto> result = await medicationService.SearchMedicationsAsync(searchDto);

            return Ok(ApiResultDto<PaginatedResultDto<MedicationDto>>.SuccessResult(result));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при получении списка препаратов");

            return StatusCode(500,
                ApiResultDto<PaginatedResultDto<MedicationDto>>.ErrorResult(
                    "Внутренняя ошибка сервера при получении списка препаратов"));
        }
    }

    /// <summary>
    ///     Получить препарат по идентификатору
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResultDto<MedicationDto>>> GetMedication(Guid id)
    {
        try
        {
            MedicationDto? medication = await medicationService.GetMedicationByIdAsync(id);
            if (medication == null)
            {
                return NotFound(ApiResultDto<MedicationDto>.ErrorResult("Препарат не найден"));
            }

            return Ok(ApiResultDto<MedicationDto>.SuccessResult(medication));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при получении препарата с ID {MedicationId}", id);

            return StatusCode(500,
                ApiResultDto<MedicationDto>.ErrorResult(
                    "Внутренняя ошибка сервера при получении препарата"));
        }
    }
}