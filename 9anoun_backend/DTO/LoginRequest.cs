using System.ComponentModel.DataAnnotations;

namespace _9anoun_backend.DTO
{
    public class LoginRequest
    {
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Required] public string Password { get; set; } = string.Empty;
    }
}

