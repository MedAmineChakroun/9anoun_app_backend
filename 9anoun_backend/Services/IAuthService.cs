using _9anoun_backend.DTO;

namespace _9anoun_backend.Services
{
    public interface IAuthService
    {
        Task<(AuthResponse? Data, string[] Errors)> RegisterAsync(RegisterRequest request);
        Task<(AuthResponse? Data, string[] Errors)> LoginAsync(LoginRequest request);
    }
}
