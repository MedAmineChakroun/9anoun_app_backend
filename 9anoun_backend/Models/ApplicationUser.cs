using Microsoft.AspNetCore.Identity;

namespace _9anoun_backend.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public LawyerProfile? LawyerProfile { get; set; }
    }
}
