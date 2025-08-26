using AdvertisingPlatforms.Services;
using Microsoft.AspNetCore.Mvc;

namespace AdvertisingPlatforms.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdvertisingController : ControllerBase
    {
        private readonly IAdvertisingService _advertisingService;
        private readonly ILogger<AdvertisingController> _logger;

        public AdvertisingController(IAdvertisingService advertisingService, ILogger<AdvertisingController> logger)
        {
            _advertisingService = advertisingService;
            _logger = logger;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return BadRequest("Файл не загружен");
                }

                if (Path.GetExtension(file.FileName).ToLower() != ".txt")
                {
                    return BadRequest("Только файлы с расширением .txt");
                }

                await _advertisingService.LoadFromFileAsync(file);

                _logger.LogInformation("Успешно загружен файл");
                return Ok(new { message = "Файл обработан успешно" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка загрузки файла");
                return StatusCode(500, new { error = "Ошибка сервера" });
            }
        }

        [HttpGet("platforms")]
        public IActionResult GetPlatformsForLocation([FromQuery] string location)
        {
            try
            {
                if (string.IsNullOrEmpty(location))
                {
                    return BadRequest("Параметр location обязательный");
                }

                var platforms = _advertisingService.FindPlatformsForLocation(location);

                return Ok(new
                {
                    location,
                    platforms,
                    count = platforms.Count
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка: {Location}", location);
                return StatusCode(500, new { error = "Ошибка сервера" });
            }
        }
    }
}
