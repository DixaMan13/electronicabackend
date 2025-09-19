using System.ComponentModel.DataAnnotations;

namespace electronica.Dtos
{
    public class NotificationCreateDto
    {
        [StringLength(200)]
        public string Subject { get; set; }

        [Required]
        [StringLength(4000)]
        public string Message { get; set; }

        // false by default; set true after it has been sent
        public bool IsSent { get; set; } = false;

        // "Admin", "Participant", "Speaker" or null/empty for broadcast
        [StringLength(50)]
        public string Role { get; set; }
    }
}
