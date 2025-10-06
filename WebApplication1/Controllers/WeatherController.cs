using Microsoft.AspNetCore.Mvc;
using WeatherWebApp.Services;
using WeatherWebApp.Models;

namespace WeatherWebApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly WeatherService _weatherService;

        public WeatherController(WeatherService weatherService)
        {
            _weatherService = weatherService;
        }

        [HttpGet("city/{city}")]
        public async Task<ActionResult<WeatherResponse>> GetWeatherByCity(string city)
        {
            try
            {
                var weather = await _weatherService.GetWeatherDataAsync(city);
                return Ok(weather);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching weather data.", details = ex.Message });
            }
        }
        [HttpGet("airquality/{city}")]
        public async Task<IActionResult> GetAirQuality(string city)
        {
            var (lat, lon) = await _weatherService.GetCoordinatesAsync(city);
            if (lat == 0 && lon == 0) return NotFound("City not found");

            var airQuality = await _weatherService.GetAirPollutionAsync(lat, lon);
            if (airQuality == null) return NotFound("Air quality data not available");

            return Ok(airQuality);
        }



    }
}
