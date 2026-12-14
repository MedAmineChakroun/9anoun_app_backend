namespace _9anoun_backend.Models
{
    public class LawyerProfile
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;
        public string BarNumber { get; set; } = string.Empty;
        public bool IsVerified { get; set; }
    }
}
