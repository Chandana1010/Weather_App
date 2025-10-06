using System.Net.Http.Json;
using System.Text.Json;

public class UnsplashService
{
    private readonly HttpClient _http;
    private readonly string _apiKey;

    public UnsplashService(HttpClient http)
    {
        _http = http;
        _apiKey = "MOzNRVlEXjcrxc3dN7872EYYTKGR0eK4xOPYWb0tZH0"; // your actual key
    }

    public async Task<string> GetCityImageUrlAsync(string city)
    {
        try
        {
            var url = $"https://api.unsplash.com/search/photos?query={Uri.EscapeDataString(city)}&client_id={_apiKey}&orientation=landscape&per_page=1";
            var response = await _http.GetFromJsonAsync<UnsplashSearchResponse>(url);

            return response?.Results?.FirstOrDefault()?.Urls?.Regular ?? "";
        }
        catch
        {
            return ""; // fallback if error
        }
    }

    private class UnsplashSearchResponse
    {
        public List<UnsplashPhoto> Results { get; set; } = new();
    }

    private class UnsplashPhoto
    {
        public UnsplashPhotoUrls Urls { get; set; } = new();
    }

    private class UnsplashPhotoUrls
    {
        public string Regular { get; set; } = "";
    }
}
