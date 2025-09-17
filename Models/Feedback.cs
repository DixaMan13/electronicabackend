using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace electronica.Models
{
    public class Feedback
    {
        [Key]
        public int FeedBackID { get; set; }
        [Required]
        public int EventID { get; set; }
        [Required]
        public int ParticipantID { get; set; }
        [Required]
        public string Question { get; set; }
        [Required]
        public string Answer { get; set; } 
        public int? Rating { get; set; } 
    }

}
