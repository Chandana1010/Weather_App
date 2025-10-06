using System.Net.Http.Json;
using Frontend.Models;

namespace Frontend.Services
{
    public class UserDataService
    {
        private readonly HttpClient _http;

        public UserDataService(HttpClient http)
        {
            _http = http;
        }

        // 🟢 Add Search History
        public async Task AddSearchHistoryAsync(SearchHistory history)
        {
            await _http.PostAsJsonAsync("api/user/search", history);
        }

        // 🟢 Get Search History by Email
        public async Task<List<SearchHistory>> GetSearchHistoryAsync(string email)
        {
            return await _http.GetFromJsonAsync<List<SearchHistory>>($"api/user/searches/{email}") ?? new();
        }

        // 🟢 Add Favourite City
        public async Task AddFavouriteCityAsync(FavouriteCity city)
        {
            await _http.PostAsJsonAsync("api/user/favourite", city);
        }

        // 🟢 Get Favourite Cities by Email
        public async Task<List<FavouriteCity>> GetFavouriteCitiesAsync(string email)
        {
            return await _http.GetFromJsonAsync<List<FavouriteCity>>($"api/user/favourites/{email}") ?? new();
        }

        // 🟢 Remove Favourite City by Email and City Name
        public async Task RemoveFavouriteCityAsync(string email, string city)
        {
            await _http.DeleteAsync($"api/user/favourite/{email}/{city}");
        }

        // ✅ Get Simple Weather Info for a City
        public async Task<SimpleWeatherInfo> GetCityWeatherAsync(string city)
        {
            return await _http.GetFromJsonAsync<SimpleWeatherInfo>($"api/user/weather/{city}")
                   ?? new SimpleWeatherInfo { Temperature = 0, Description = "Unavailable" };
        }

        // ✅ Remove a City from Recent Search History
        public async Task RemoveSearchHistoryAsync(string email, string city)
        {
            await _http.DeleteAsync($"api/user/search/{email}/{city}");
        }
    }
}
