using System.ComponentModel.DataAnnotations;

namespace electronica.Dtos
{
    public class FeedbackCreateDto
    {
        [Required]
        public int EventID { get; set; }

        [Required]
        public int ParticipantID { get; set; }

        [Required]
        [StringLength(1000)]
        public string Question { get; set; }

        [Required]
        [StringLength(4000)]
        public string Answer { get; set; }

        // optional rating 1..5
        [Range(1, 5)]
        public int? Rating { get; set; }
    }
}
