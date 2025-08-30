namespace RecipePlanning.Web.Controllers.Api;

/// <summary>
///     API контроллер для работы с пациентами
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _patientService;
    private readonly ILogger<PatientsController> _logger;

    public PatientsController(IPatientService patientService, ILogger<PatientsController> logger)
    {
        _patientService = patientService;
        _logger = logger;
    }

    /// <summary>
    ///     Получить список пациентов с поиском и пагинацией
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResultDto<PaginatedResultDto<PatientDto>>>> GetPatients(
        [FromQuery] PatientSearchDto searchDto)
    {
        try
        {
            PaginatedResultDto<PatientDto> result = await _patientService.SearchPatientsAsync(searchDto);

            return Ok(ApiResultDto<PaginatedResultDto<PatientDto>>.SuccessResult(result));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении списка пациентов");

            return StatusCode(500,
                ApiResultDto<PaginatedResultDto<PatientDto>>.ErrorResult(
                    "Внутренняя ошибка сервера при получении списка пациентов"));
        }
    }

    /// <summary>
    ///     Получить пациента по идентификатору
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResultDto<PatientDto>>> GetPatient(Guid id)
    {
        try
        {
            PatientDto? patient = await _patientService.GetPatientByIdAsync(id);
            if (patient == null)
            {
                return NotFound(ApiResultDto<PatientDto>.ErrorResult("Пациент не найден"));
            }

            return Ok(ApiResultDto<PatientDto>.SuccessResult(patient));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении пациента с ID {PatientId}", id);

            return StatusCode(500,
                ApiResultDto<PatientDto>.ErrorResult(
                    "Внутренняя ошибка сервера при получении пациента"));
        }
    }

    /// <summary>
    ///     Создать нового пациента
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ApiResultDto<PatientDto>>> CreatePatient(
        [FromBody] CreatePatientDto createDto)
    {
        try
        {
            PatientDto patient = await _patientService.CreatePatientAsync(createDto);

            return CreatedAtAction(nameof(GetPatient),
                new
                {
                    id = patient.Id,
                },
                ApiResultDto<PatientDto>.SuccessResult(patient, "Пациент успешно создан"));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResultDto<PatientDto>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при создании пациента");

            return StatusCode(500,
                ApiResultDto<PatientDto>.ErrorResult(
                    "Внутренняя ошибка сервера при создании пациента"));
        }
    }

    /// <summary>
    ///     Удалить пациента
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResultDto>> DeletePatient(Guid id)
    {
        try
        {
            bool success = await _patientService.DeletePatientAsync(id);
            if (!success)
            {
                return NotFound(ApiResultDto.ErrorResult("Пациент не найден"));
            }

            return Ok(ApiResultDto.SuccessResult("Пациент успешно удален"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении пациента с ID {PatientId}", id);

            return StatusCode(500,
                ApiResultDto.ErrorResult(
                    "Внутренняя ошибка сервера при удалении пациента"));
        }
    }
}