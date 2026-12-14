namespace _9anoun_backend.Models
{
    // Question posée par un citoyen.
    public class ForumQuestion
    {
        public int Id { get; set; }

        public string AuthorId { get; set; } = string.Empty;
        public ApplicationUser Author { get; set; } = null!;

        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;

        // famille | travail | penal | immobilier | societes | civil | autre
        public string Category { get; set; } = "autre";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<ForumAnswer> Answers { get; set; } = new();
    }
}
