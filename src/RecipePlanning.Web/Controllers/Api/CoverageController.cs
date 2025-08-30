namespace RecipePlanning.Web.Controllers.Api;

/// <summary>
///     API контроллер для работы с обеспеченностью
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CoverageController : ControllerBase
{
    private readonly ICoverageService _coverageService;
    private readonly ILogger<CoverageController> _logger;

    public CoverageController(ICoverageService coverageService, ILogger<CoverageController> logger)
    {
        _coverageService = coverageService;
        _logger = logger;
    }

    /// <summary>
    ///     Получить отчет по обеспеченности пациента
    /// </summary>
    [HttpGet("patients/{patientId:guid}")]
    public async Task<ActionResult<ApiResultDto<PatientCoverageReportDto>>> GetPatientCoverage(Guid patientId)
    {
        try
        {
            PatientCoverageReportDto? report = await _coverageService.GetPatientCoverageReportAsync(patientId);
            if (report == null)
            {
                return NotFound(ApiResultDto<PatientCoverageReportDto>.ErrorResult("Пациент не найден"));
            }

            return Ok(ApiResultDto<PatientCoverageReportDto>.SuccessResult(report));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении отчета по обеспеченности пациента {PatientId}", patientId);

            return StatusCode(500,
                ApiResultDto<PatientCoverageReportDto>.ErrorResult(
                    "Внутренняя ошибка сервера при получении отчета по обеспеченности"));
        }
    }

    /// <summary>
    ///     Пересчитать обеспеченность для всех пациентов
    /// </summary>
    [HttpPost("calculate")]
    public async Task<ActionResult<ApiResultDto>> CalculateCoverage()
    {
        try
        {
            await _coverageService.CalculateCoverageForAllPatientsAsync();

            return Ok(ApiResultDto.SuccessResult("Обеспеченность успешно пересчитана"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при пересчете обеспеченности");

            return StatusCode(500,
                ApiResultDto.ErrorResult(
                    "Внутренняя ошибка сервера при пересчете обеспеченности"));
        }
    }

    /// <summary>
    ///     Пересчитать обеспеченность для конкретного пациента
    /// </summary>
    [HttpPost("patients/{patientId:guid}/calculate")]
    public async Task<ActionResult<ApiResultDto>> CalculatePatientCoverage(Guid patientId)
    {
        try
        {
            await _coverageService.CalculateCoverageForPatientAsync(patientId);

            return Ok(ApiResultDto.SuccessResult("Обеспеченность пациента успешно пересчитана"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при пересчете обеспеченности пациента {PatientId}", patientId);

            return StatusCode(500,
                ApiResultDto.ErrorResult(
                    "Внутренняя ошибка сервера при пересчете обеспеченности пациента"));
        }
    }

    /// <summary>
    ///     Получить периоды обеспеченности пациента по препарату
    /// </summary>
    [HttpGet("patients/{patientId:guid}/medications/{medicationId:guid}")]
    public async Task<ActionResult<ApiResultDto<List<CoveragePeriodDto>>>> GetPatientMedicationCoverage(
        Guid patientId,
        Guid medicationId)
    {
        try
        {
            List<CoveragePeriodDto> periods = await _coverageService.GetPatientMedicationCoverageAsync(patientId, medicationId);

            return Ok(ApiResultDto<List<CoveragePeriodDto>>.SuccessResult(periods));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Ошибка при получении обеспеченности пациента {PatientId} по препарату {MedicationId}",
                patientId,
                medicationId);

            return StatusCode(500,
                ApiResultDto<List<CoveragePeriodDto>>.ErrorResult(
                    "Внутренняя ошибка сервера при получении обеспеченности по препарату"));
        }
    }
}