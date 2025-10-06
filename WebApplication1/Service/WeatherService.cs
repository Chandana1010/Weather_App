using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;
using WeatherWebApp.Models;

namespace WeatherWebApp.Services
{
    public class WeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly string _openWeatherApiKey;
        private readonly string _unsplashApiKey;
        private readonly ILogger<WeatherService> _logger;
        private readonly IMemoryCache _cache;

        public WeatherService(HttpClient httpClient, IConfiguration configuration, ILogger<WeatherService> logger, IMemoryCache cache)
        {
            _httpClient = httpClient;
            _openWeatherApiKey = configuration["OpenWeatherMap:ApiKey"] ?? throw new ArgumentNullException("OpenWeatherMap:ApiKey");
            _unsplashApiKey = configuration["Unsplash:ApiKey"] ?? throw new ArgumentNullException("Unsplash:ApiKey");
            _logger = logger;
            _cache = cache;
        }

        public async Task<WeatherResponse> GetWeatherDataAsync(string city)
        {
            if (string.IsNullOrWhiteSpace(city) || city.Length < 2)
                throw new ArgumentException("City name must be at least 2 characters long.");

            string cacheKey = $"Weather_{city.ToLower().Trim()}";
            if (_cache.TryGetValue(cacheKey, out WeatherResponse? cachedResponse) && cachedResponse != null)
            {
                _logger.LogInformation("Returning cached weather data for {City}", city);
                return cachedResponse;
            }

            var currentUrl = $"http://api.openweathermap.org/data/2.5/weather?q={Uri.EscapeDataString(city)}&appid={_openWeatherApiKey}&units=metric";
            var forecastUrl = $"http://api.openweathermap.org/data/2.5/forecast?q={Uri.EscapeDataString(city)}&appid={_openWeatherApiKey}&units=metric";

            var currentResponse = await _httpClient.GetAsync(currentUrl);
            currentResponse.EnsureSuccessStatusCode();
            var currentData = await currentResponse.Content.ReadFromJsonAsync<OpenWeatherCurrent>() ?? throw new InvalidOperationException("Failed to deserialize current weather data.");

            var airQuality = await GetAirPollutionAsync(currentData.Coord.Lat, currentData.Coord.Lon);

            var forecastResponse = await _httpClient.GetAsync(forecastUrl);
            forecastResponse.EnsureSuccessStatusCode();
            var forecastData = await forecastResponse.Content.ReadFromJsonAsync<OpenWeatherForecast>() ?? throw new InvalidOperationException("Failed to deserialize forecast data.");

            string imageUrl = await GetCityImageAsync(city);

            var dailyForecasts = forecastData.List
                .GroupBy(f => DateTimeOffset.FromUnixTimeSeconds(f.Dt).Date)
                .Skip(1)
                .Take(5)
                .Select(g => new DailyForecast
                {
                    Date = g.Key,
                    MinTemperature = g.Min(f => f.Main.Temp),
                    MaxTemperature = g.Max(f => f.Main.Temp),
                    Description = g.First().Weather.Length > 0 ? g.First().Weather[0].Description : string.Empty,
                    Icon = g.First().Weather.Length > 0 ? g.First().Weather[0].Icon : string.Empty
                }).ToList();

            var result = new WeatherResponse
            {
                Current = new CurrentWeather
                {
                    City = currentData.Name,
                    Temperature = currentData.Main.Temp,
                    FeelsLike = currentData.Main.Feels_Like,
                    Description = currentData.Weather.Length > 0 ? currentData.Weather[0].Description : string.Empty,
                    Humidity = currentData.Main.Humidity,
                    WindSpeed = currentData.Wind.Speed,
                    Icon = currentData.Weather.Length > 0 ? currentData.Weather[0].Icon : string.Empty,
                    ImageUrl = imageUrl,
                    Recommendations = GenerateRecommendations(currentData)
                },
                Hourly = forecastData.List.Take(24).Select(h => new HourlyForecast
                {
                    Time = DateTimeOffset.FromUnixTimeSeconds(h.Dt).DateTime,
                    Temperature = h.Main.Temp,
                    FeelsLike = h.Main.Feels_Like,
                    Humidity = h.Main.Humidity,
                    WindSpeed = h.Wind.Speed,
                    Description = h.Weather.Length > 0 ? h.Weather[0].Description : string.Empty,
                    Icon = h.Weather.Length > 0 ? h.Weather[0].Icon : string.Empty,
                    PrecipitationProbability = h.Pop is double pop ? pop * 100 : 0
                    // ✅ Extracted and converted from 0.0-1.0 to 0-100
                }).ToList(),
                Daily = dailyForecasts,
                AirQuality = airQuality
            };

            _cache.Set(cacheKey, result, TimeSpan.FromMinutes(10));
            return result;
        }

        private List<string> GenerateRecommendations(OpenWeatherCurrent data)
        {
            var recommendations = new List<string>();
            string description = data.Weather.Length > 0 ? data.Weather[0].Description.ToLower() : "";

            if (data.Main.Temp < 10)
                recommendations.Add("It's quite cold, wear warm clothes.");
            else if (data.Main.Temp > 30)
                recommendations.Add("It's hot outside, stay hydrated.");

            if (data.Wind.Speed > 10)
                recommendations.Add("Windy conditions, be cautious if you're going out.");

            if (description.Contains("rain") || description.Contains("drizzle") || description.Contains("thunderstorm"))
                recommendations.Add("It's rainy, carry an umbrella.");

            if (data.Main.Humidity > 80)
                recommendations.Add("High humidity, dress lightly.");

            if (recommendations.Count == 0)
                recommendations.Add("The weather looks fine. Have a great day!");

            return recommendations;
        }

        public async Task<(double lat, double lon)> GetCoordinatesAsync(string city)
        {
            var url = $"http://api.openweathermap.org/geo/1.0/direct?q={city}&limit=1&appid={_openWeatherApiKey}";
            var result = await _httpClient.GetFromJsonAsync<List<GeoCodingResponse>>(url);
            var location = result?.FirstOrDefault();
            return location == null ? (0, 0) : (location.Lat, location.Lon);
        }

        public async Task<AirQuality?> GetAirPollutionAsync(double lat, double lon)
        {
            try
            {
                var url = $"http://api.openweathermap.org/data/2.5/air_pollution?lat={lat}&lon={lon}&appid={_openWeatherApiKey}";
                var response = await _httpClient.GetFromJsonAsync<AirPollutionResponse>(url);
                var airData = response?.List?.FirstOrDefault();
                if (airData == null) return null;

                return new AirQuality
                {
                    Aqi = airData.Main.Aqi,
                    Co = airData.Components.Co,
                    No = airData.Components.No,
                    No2 = airData.Components.No2,
                    O3 = airData.Components.O3,
                    So2 = airData.Components.So2,
                    Pm2_5 = airData.Components.Pm2_5,
                    Pm10 = airData.Components.Pm10,
                    Nh3 = airData.Components.Nh3
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching air pollution data for lat: {lat}, lon: {lon}", lat, lon);
                return null;
            }
        }

        private async Task<string> GetCityImageAsync(string city)
        {
            try
            {
                var unsplashUrl = $"https://api.unsplash.com/search/photos?query={Uri.EscapeDataString(city)}&per_page=1&client_id={_unsplashApiKey}";
                var response = await _httpClient.GetAsync(unsplashUrl);
                response.EnsureSuccessStatusCode();
                var data = await response.Content.ReadFromJsonAsync<UnsplashResponse>();
                return data?.Results?.FirstOrDefault()?.Urls?.Regular ?? "https://via.placeholder.com/800x600?text=No+Image+Available";
            }
            catch
            {
                return "https://via.placeholder.com/800x600?text=No+Image+Available";
            }
        }
    }
}
