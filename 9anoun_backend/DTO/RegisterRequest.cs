using System.ComponentModel.DataAnnotations;

namespace _9anoun_backend.DTO
{
    public class RegisterRequest
    {
        [Required] public string FullName { get; set; } = string.Empty;
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Required, MinLength(8)] public string Password { get; set; } = string.Empty;
        [Required] public string Role { get; set; } = "Citoyen";   // "Citoyen" or "Lawyer"
        public string? BarNumber { get; set; }                      // required if Lawyer
    }
}
