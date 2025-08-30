namespace RecipePlanning.Web.Controllers.Api;

/// <summary>
///     API контроллер для работы с импортом данных
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ImportController(IImportService importService, ILogger<ImportController> logger) : ControllerBase
{
    /// <summary>
    ///     Импортировать данные из XML файла
    /// </summary>
    [HttpPost("xml")]
    public async Task<ActionResult<ApiResultDto<ImportResultDto>>> ImportXml(IFormFile file)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(ApiResultDto<ImportResultDto>.ErrorResult("Файл не выбран"));
            }

            if (!file.FileName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(ApiResultDto<ImportResultDto>.ErrorResult("Поддерживаются только XML файлы"));
            }

            await using Stream stream = file.OpenReadStream();
            ImportResultDto result = await importService.ImportXmlAsync(stream);

            return Ok(ApiResultDto<ImportResultDto>.SuccessResult(result,
                result.Success
                    ? "Импорт выполнен успешно"
                    : "Импорт выполнен с ошибками"));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при импорте XML файла {FileName}", file?.FileName);

            return StatusCode(500,
                ApiResultDto<ImportResultDto>.ErrorResult(
                    "Внутренняя ошибка сервера при импорте файла"));
        }
    }

    /// <summary>
    ///     Проверить структуру XML файла без импорта
    /// </summary>
    [HttpPost("xml/validate")]
    public async Task<ActionResult<ApiResultDto<ImportResultDto>>> ValidateXml(IFormFile file)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(ApiResultDto<ImportResultDto>.ErrorResult("Файл не выбран"));
            }

            if (!file.FileName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(ApiResultDto<ImportResultDto>.ErrorResult("Поддерживаются только XML файлы"));
            }

            await using Stream stream = file.OpenReadStream();
            ImportResultDto statistics = await importService.ValidateXmlAsync(stream);

            return Ok(ApiResultDto<ImportResultDto>.SuccessResult(statistics,
                "Файл валиден и готов к импорту"));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при валидации XML файла {FileName}", file?.FileName);

            return StatusCode(500,
                ApiResultDto<ImportResultDto>.ErrorResult(
                    "Внутренняя ошибка сервера при валидации файла"));
        }
    }
}