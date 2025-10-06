using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Frontend.Services
{
    public class CustomAuthStateProvider : AuthenticationStateProvider
    {
        private readonly SupabaseAuthService _authService;

        public CustomAuthStateProvider(SupabaseAuthService authService)
        {
            _authService = authService;
            _authService.AuthStateChanged += NotifyUserAuthentication;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var isLoggedIn = await _authService.IsLoggedIn();

            if (isLoggedIn)
            {
                var email = await _authService.GetUserEmail() ?? "";
                var username = await _authService.GetUsername() ?? "User";

                var identity = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, username),
                    new Claim(ClaimTypes.Email, email)
                }, "supabase");

                var user = new ClaimsPrincipal(identity);
                return new AuthenticationState(user);
            }

            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }

        public void NotifyUserAuthentication()
        {
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }
    }
}
