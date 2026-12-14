using System.ComponentModel.DataAnnotations;

namespace _9anoun_backend.DTO
{
    public class CreateQuestionRequest
    {
        [Required, StringLength(150, MinimumLength = 10)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(4000, MinimumLength = 20)]
        public string Body { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = "autre";
    }

    public class CreateAnswerRequest
    {
        [Required, StringLength(4000, MinimumLength = 20)]
        public string Body { get; set; } = string.Empty;
    }
}
