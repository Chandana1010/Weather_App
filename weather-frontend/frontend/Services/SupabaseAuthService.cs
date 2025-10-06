using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.JSInterop;

public class SupabaseAuthService
{
    private readonly HttpClient _http;
    private readonly IJSRuntime _js;

    private const string SUPABASE_URL = "https://nonprayewvhjqvicolzv.supabase.co";
    private const string SUPABASE_API_KEY = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6Im5vbnByYXlld3ZoanF2aWNvbHp2Iiwicm9sZSI6ImFub24iLCJpYXQiOjE3NTA2NTM4NTEsImV4cCI6MjA2NjIyOTg1MX0.tgD6_Mt97wUE0LOlw0V2ILipNILmtxXJrLp999R4Ik0";

    public event Action? AuthStateChanged;

    public SupabaseAuthService(HttpClient http, IJSRuntime js)
    {
        _http = http;
        _js = js;
    }

    public async Task<bool> Register(string email, string password, string username)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, $"{SUPABASE_URL}/auth/v1/signup");

        var payload = JsonSerializer.Serialize(new
        {
            email,
            password,
            data = new { username }
        });

        request.Content = new StringContent(payload, Encoding.UTF8, "application/json");
        request.Headers.Add("apikey", SUPABASE_API_KEY);
        request.Headers.Add("Authorization", $"Bearer {SUPABASE_API_KEY}");

        var response = await _http.SendAsync(request);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> Login(string email, string password)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, $"{SUPABASE_URL}/auth/v1/token?grant_type=password");

        var payload = JsonSerializer.Serialize(new { email, password });
        request.Content = new StringContent(payload, Encoding.UTF8, "application/json");
        request.Headers.Add("apikey", SUPABASE_API_KEY);
        request.Headers.Add("Authorization", $"Bearer {SUPABASE_API_KEY}");

        var response = await _http.SendAsync(request);
        if (!response.IsSuccessStatusCode)
            return false;

        var json = await response.Content.ReadFromJsonAsync<AuthResponse>();

        await _js.InvokeVoidAsync("sessionStorage.setItem", "access_token", json?.access_token);
        await _js.InvokeVoidAsync("sessionStorage.setItem", "user_email", json?.user?.email);
        await _js.InvokeVoidAsync("sessionStorage.setItem", "username", json?.user?.user_metadata?.username ?? "User");

        AuthStateChanged?.Invoke();
        return true;
    }

    public async Task Logout()
    {
        await _js.InvokeVoidAsync("sessionStorage.removeItem", "access_token");
        await _js.InvokeVoidAsync("sessionStorage.removeItem", "user_email");
        await _js.InvokeVoidAsync("sessionStorage.removeItem", "username");

        AuthStateChanged?.Invoke();
    }

    public async Task<bool> IsLoggedIn()
    {
        var token = await _js.InvokeAsync<string>("sessionStorage.getItem", "access_token");
        return !string.IsNullOrWhiteSpace(token);
    }

    public async Task<string?> GetUserEmail() =>
        await _js.InvokeAsync<string>("sessionStorage.getItem", "user_email");

    public async Task<string?> GetUsername() =>
        await _js.InvokeAsync<string>("sessionStorage.getItem", "username");

    public async Task<SupabaseUser?> GetUserAsync()
    {
        var email = await _js.InvokeAsync<string>("sessionStorage.getItem", "user_email");
        var username = await _js.InvokeAsync<string>("sessionStorage.getItem", "username");

        if (string.IsNullOrWhiteSpace(email))
            return null;

        return new SupabaseUser
        {
            email = email,
            user_metadata = new SupabaseUserMetadata
            {
                username = username ?? "User"
            }
        };
    }

    // Models used in Auth response
    public class AuthResponse
    {
        public string access_token { get; set; } = string.Empty;
        public SupabaseUser user { get; set; } = new();
    }

    public class SupabaseUser
    {
        public string email { get; set; } = string.Empty;
        public SupabaseUserMetadata user_metadata { get; set; } = new();
    }

    public class SupabaseUserMetadata
    {
        public string username { get; set; } = string.Empty;
    }
}
