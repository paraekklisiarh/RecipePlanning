namespace RecipePlanning.Web.Controllers.Api;

/// <summary>
///     API контроллер для работы с потребностями пациентов в препаратах
/// </summary>
[ApiController]
[Route("api/patients/{patientId:guid}/needs")]
public class PatientNeedsController : ControllerBase
{
    private readonly IPatientMedicationNeedService _needService;
    private readonly ILogger<PatientNeedsController> _logger;

    public PatientNeedsController(IPatientMedicationNeedService needService, ILogger<PatientNeedsController> logger)
    {
        _needService = needService;
        _logger = logger;
    }

    /// <summary>
    ///     Получить потребности пациента в препаратах
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResultDto<List<PatientMedicationNeedDto>>>> GetPatientNeeds(Guid patientId)
    {
        try
        {
            List<PatientMedicationNeedDto> needs = await _needService.GetPatientNeedsAsync(patientId);

            return Ok(ApiResultDto<List<PatientMedicationNeedDto>>.SuccessResult(needs));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении потребностей пациента с ID {PatientId}", patientId);

            return StatusCode(500,
                ApiResultDto<List<PatientMedicationNeedDto>>.ErrorResult(
                    "Внутренняя ошибка сервера при получении потребностей пациента"));
        }
    }

    /// <summary>
    ///     Получить потребность пациента по идентификатору
    /// </summary>
    [HttpGet("{needId:guid}")]
    public async Task<ActionResult<ApiResultDto<PatientMedicationNeedDto>>> GetPatientNeed(Guid patientId, Guid needId)
    {
        try
        {
            PatientMedicationNeedDto? need = await _needService.GetPatientNeedByIdAsync(patientId, needId);
            if (need == null)
            {
                return NotFound(ApiResultDto<PatientMedicationNeedDto>.ErrorResult("Потребность не найдена"));
            }

            return Ok(ApiResultDto<PatientMedicationNeedDto>.SuccessResult(need));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении потребности с ID {NeedId} для пациента {PatientId}", needId, patientId);

            return StatusCode(500,
                ApiResultDto<PatientMedicationNeedDto>.ErrorResult(
                    "Внутренняя ошибка сервера при получении потребности"));
        }
    }

    /// <summary>
    ///     Создать потребность пациента в препарате
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ApiResultDto<PatientMedicationNeedDto>>> CreatePatientNeed(
        Guid patientId,
        [FromBody] CreatePatientMedicationNeedDto createDto)
    {
        try
        {
            if (createDto.PatientId != patientId)
            {
                return BadRequest(ApiResultDto<PatientMedicationNeedDto>.ErrorResult(
                    "ID пациента в URL не совпадает с ID в данных"));
            }

            PatientMedicationNeedDto need = await _needService.CreatePatientNeedAsync(createDto);

            return CreatedAtAction(nameof(GetPatientNeed),
                new
                {
                    patientId,
                    needId = need.Id,
                },
                ApiResultDto<PatientMedicationNeedDto>.SuccessResult(need, "Потребность успешно создана"));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResultDto<PatientMedicationNeedDto>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при создании потребности для пациента {PatientId}", patientId);

            return StatusCode(500,
                ApiResultDto<PatientMedicationNeedDto>.ErrorResult(
                    "Внутренняя ошибка сервера при создании потребности"));
        }
    }

    /// <summary>
    ///     Обновить потребность пациента в препарате
    /// </summary>
    [HttpPut("{needId:guid}")]
    public async Task<ActionResult<ApiResultDto<PatientMedicationNeedDto>>> UpdatePatientNeed(
        Guid patientId,
        Guid needId,
        [FromBody] UpdatePatientMedicationNeedDto updateDto)
    {
        try
        {
            PatientMedicationNeedDto? need = await _needService.UpdatePatientNeedAsync(patientId, needId, updateDto);
            if (need == null)
            {
                return NotFound(ApiResultDto<PatientMedicationNeedDto>.ErrorResult("Потребность не найдена"));
            }

            return Ok(ApiResultDto<PatientMedicationNeedDto>.SuccessResult(need, "Потребность успешно обновлена"));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ApiResultDto<PatientMedicationNeedDto>.ErrorResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обновлении потребности {NeedId} для пациента {PatientId}", needId, patientId);

            return StatusCode(500,
                ApiResultDto<PatientMedicationNeedDto>.ErrorResult(
                    "Внутренняя ошибка сервера при обновлении потребности"));
        }
    }

    /// <summary>
    ///     Удалить потребность пациента в препарате
    /// </summary>
    [HttpDelete("{needId:guid}")]
    public async Task<ActionResult<ApiResultDto>> DeletePatientNeed(Guid patientId, Guid needId)
    {
        try
        {
            bool success = await _needService.DeletePatientNeedAsync(patientId, needId);
            if (!success)
            {
                return NotFound(ApiResultDto.ErrorResult("Потребность не найдена"));
            }

            return Ok(ApiResultDto.SuccessResult("Потребность успешно удалена"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении потребности {NeedId} для пациента {PatientId}", needId, patientId);

            return StatusCode(500,
                ApiResultDto.ErrorResult(
                    "Внутренняя ошибка сервера при удалении потребности"));
        }
    }
}