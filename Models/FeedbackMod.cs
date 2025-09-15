using System.ComponentModel.DataAnnotations;

namespace electronica.Models
{
    public class FeedbackMod
    {
        [Key]
        public int FeedBackID { get; set; }
        public int EventID { get; set; }
        public int ParticipantID { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
    }
}
