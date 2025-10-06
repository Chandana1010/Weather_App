using frontend;
using Frontend;
using Frontend.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Components.Authorization; // ✅ Required
using MudBlazor.Services;
using Supabase;
using System.Net.Http;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// ✅ HTTP Client for backend API
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7073/") // Your backend API URL
});

// ✅ Register app services
builder.Services.AddScoped<WeatherService>();
builder.Services.AddScoped<SupabaseAuthService>();
builder.Services.AddScoped<UserDataService>();
builder.Services.AddScoped<UnsplashService>();
builder.Services.AddMudServices();
//sumne
builder.Services.AddScoped<WeatherService>();
builder.Services.AddScoped<UserDataService>();
builder.Services.AddAuthorizationCore();


// ✅ Supabase Client
builder.Services.AddSingleton(provider =>
{
    var url = "https://nonprayewvhjqvicolzv.supabase.co";
    var key = "your-supabase-api-key"; // hide this in production

    var options = new SupabaseOptions { };
    return new Supabase.Client(url, key, options);
});

// ✅ Authentication
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();

await builder.Build().RunAsync();
