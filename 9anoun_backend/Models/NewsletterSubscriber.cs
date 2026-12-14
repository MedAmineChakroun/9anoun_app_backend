namespace _9anoun_backend.Models
{
    public class NewsletterSubscriber
    {
        public int Id { get; set; }

        // Adresse en minuscules, unique.
        public string Email { get; set; } = string.Empty;

        // Compte lié : renseigné seulement si l'abonné était connecté avec cette même adresse.
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        public DateTime SubscribedAt { get; set; } = DateTime.UtcNow;
    }
}
