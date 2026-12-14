namespace _9anoun_backend.Models
{
    // Réponse d'un avocat à une question.
    public class ForumAnswer
    {
        public int Id { get; set; }

        public int QuestionId { get; set; }
        public ForumQuestion Question { get; set; } = null!;

        public string LawyerId { get; set; } = string.Empty;
        public ApplicationUser Lawyer { get; set; } = null!;

        public string Body { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
