using System.ComponentModel.DataAnnotations;

namespace _9anoun_backend.DTO
{
    public class NewsletterRequest
    {
        [Required, EmailAddress, MaxLength(256)]
        public string Email { get; set; } = string.Empty;
    }
}
