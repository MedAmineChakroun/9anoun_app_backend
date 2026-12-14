using _9anoun_backend.Data;
using _9anoun_backend.DTO;
using _9anoun_backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace _9anoun_backend.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly TokenService _tokenService;
        private readonly AppDbContext _db;

        public AuthService(UserManager<ApplicationUser> userManager, TokenService tokenService, AppDbContext db)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _db = db;
        }

        public async Task<(AuthResponse? Data, string[] Errors)> RegisterAsync(RegisterRequest request)
        {
            if (request.Role != Roles.Citoyen && request.Role != Roles.Lawyer)
                return (null, new[] { "Role must be Citoyen or Lawyer." });

            var isLawyer = request.Role == Roles.Lawyer;

            if (isLawyer)
            {
                if (string.IsNullOrWhiteSpace(request.BarNumber))
                    return (null, new[] { "BarNumber is required for lawyers." });

                if (await _db.LawyerProfiles.AnyAsync(l => l.BarNumber == request.BarNumber))
                    return (null, new[] { "This bar number is already registered." });
            }

            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FullName = request.FullName
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
                return (null, result.Errors.Select(e => e.Description).ToArray());

            await _userManager.AddToRoleAsync(user, request.Role);

            if (isLawyer)
            {
                _db.LawyerProfiles.Add(new LawyerProfile
                {
                    UserId = user.Id,
                    BarNumber = request.BarNumber!.Trim()
                });
                await _db.SaveChangesAsync();
            }

            return (await BuildResponseAsync(user), Array.Empty<string>());
        }

        public async Task<(AuthResponse? Data, string[] Errors)> LoginAsync(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user is null || !await _userManager.CheckPasswordAsync(user, request.Password))
                return (null, new[] { "Invalid email or password." });

            return (await BuildResponseAsync(user), Array.Empty<string>());
        }

        private async Task<AuthResponse> BuildResponseAsync(ApplicationUser user)
        {
            var (token, expiresAt, roles) = await _tokenService.CreateTokenAsync(user);
            return new AuthResponse(token, expiresAt, user.Id, user.Email!, user.FullName, roles);
        }
    }
}
