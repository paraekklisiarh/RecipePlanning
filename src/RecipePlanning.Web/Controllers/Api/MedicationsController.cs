namespace RecipePlanning.Web.Controllers.Api;

/// <summary>
///     API контроллер для работы с препаратами
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class MedicationsController : ControllerBase
{
    private readonly IMedicationService _medicationService;
    private readonly ILogger<MedicationsController> _logger;

    public MedicationsController(IMedicationService medicationService, ILogger<MedicationsController> logger)
    {
        _medicationService = medicationService;
        _logger = logger;
    }

    /// <summary>
    ///     Получить список препаратов с поиском и пагинацией
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResultDto<PaginatedResultDto<MedicationDto>>>> GetMedications(
        [FromQuery] MedicationSearchDto searchDto)
    {
        try
        {
            PaginatedResultDto<MedicationDto> result = await _medicationService.SearchMedicationsAsync(searchDto);

            return Ok(ApiResultDto<PaginatedResultDto<MedicationDto>>.SuccessResult(result));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении списка препаратов");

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
            MedicationDto? medication = await _medicationService.GetMedicationByIdAsync(id);
            if (medication == null)
            {
                return NotFound(ApiResultDto<MedicationDto>.ErrorResult("Препарат не найден"));
            }

            return Ok(ApiResultDto<MedicationDto>.SuccessResult(medication));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении препарата с ID {MedicationId}", id);

            return StatusCode(500,
                ApiResultDto<MedicationDto>.ErrorResult(
                    "Внутренняя ошибка сервера при получении препарата"));
        }
    }
}