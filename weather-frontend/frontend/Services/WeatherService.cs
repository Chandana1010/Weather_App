using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Frontend.Models;

namespace Frontend.Services
{
    public class WeatherService
    {
        private readonly HttpClient _httpClient;

        public WeatherService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            // BaseAddress should already be set in Program.cs
        }

        public async Task<WeatherResponse> GetWeatherByCityAsync(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
                throw new ArgumentException("City name cannot be empty.");

            try
            {
                var response = await _httpClient.GetAsync($"api/weather/city/{Uri.EscapeDataString(city)}");

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                    throw new Exception(error?.Message ?? $"Error fetching weather data for '{city}'");
                }

                var result = await response.Content.ReadFromJsonAsync<WeatherResponse>();
                return result ?? throw new Exception("Failed to parse weather data.");
            }
            catch (HttpRequestException ex)
            {
                throw new Exception("Network error occurred while contacting the weather API.", ex);
            }
            catch (NotSupportedException ex)
            {
                throw new Exception("The content type is not supported for deserialization.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Unexpected error: {ex.Message}", ex);
            }
        }
    }

    public class ErrorResponse
    {
        public string Message { get; set; } = string.Empty;
    }
}
