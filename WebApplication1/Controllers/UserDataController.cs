using Microsoft.AspNetCore.Mvc;
using WeatherWebApp.Models;
using WeatherWebApp.Services;

namespace WeatherWebApp.Controllers
{
    [ApiController]
    [Route("api/user")]
    public class UserDataController : ControllerBase
    {
        private readonly SearchHistoryService _searchService;
        private readonly FavouriteCityService _favouriteService;
        private readonly WeatherService _weatherService;

        public UserDataController(
            SearchHistoryService searchService,
            FavouriteCityService favouriteService,
            WeatherService weatherService)
        {
            _searchService = searchService;
            _favouriteService = favouriteService;
            _weatherService = weatherService;
        }

        [HttpPost("search")]
        public async Task<IActionResult> AddSearch([FromBody] SearchHistory history)
        {
            await _searchService.AddSearchAsync(history);
            return Ok();
        }

        [HttpGet("searches/{email}")]
        public async Task<IActionResult> GetSearches(string email)
        {
            var searches = await _searchService.GetRecentSearchesAsync(email);
            return Ok(searches);
        }

        [HttpPost("favourite")]
        public async Task<IActionResult> AddFavourite([FromBody] FavouriteCity fav)
        {
            await _favouriteService.AddFavouriteAsync(fav);
            return Ok();
        }

        [HttpGet("favourites/{email}")]
        public async Task<IActionResult> GetFavourites(string email)
        {
            var favourites = await _favouriteService.GetFavouritesAsync(email);
            return Ok(favourites);
        }

        [HttpDelete("favourite/{email}/{city}")]
        public async Task<IActionResult> RemoveFavourite(string email, string city)
        {
            await _favouriteService.RemoveFavouriteAsync(email, city);
            return Ok();
        }

        [HttpDelete("search/{email}/{city}")]
        public async Task<IActionResult> RemoveSearch(string email, string city)
        {
            await _searchService.RemoveSearchAsync(email, city);
            return Ok();
        }


        // ✅ NEW: Weather endpoint to return Temperature and Description
        [HttpGet("weather/{city}")]
        public async Task<IActionResult> GetSimpleWeather(string city)
        {
            var data = await _weatherService.GetWeatherDataAsync(city);
            if (data?.Current == null)
                return NotFound();

            return Ok(new SimpleWeatherInfo
            {
                Temperature = data.Current.Temperature,
                Description = data.Current.Description
            });

        }
    }
}
