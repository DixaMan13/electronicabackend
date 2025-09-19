using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using electronica.Data;
using electronica.Models;
using electronica.Dtos;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.Extensions.Logging;

namespace electronica.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly ElectronicaDbContext _db;
        private readonly ILogger<NotificationsController> _logger;

        public NotificationsController(ElectronicaDbContext db, ILogger<NotificationsController> logger)
        {
            _db = db;
            _logger = logger;
        }

        // POST: api/notifications
        // Admin creates a notification 
        [HttpPost]
        public async Task<IActionResult> CreateNotification([FromBody] NotificationCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var notif = new Notification
            {
                Subject = dto.Subject,
                Message = dto.Message,
                Role = dto.Role,
                IsSent = dto.IsSent
            };

            _db.Notifications.Add(notif);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetNotificationById), new { id = notif.NotifID }, notif);
        }

        // GET: api/notifications/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetNotificationById(int id)
        {
            var n = await _db.Notifications.FindAsync(id);
            if (n == null) return NotFound();
            return Ok(n);
        }

        // GET: api/notifications/role/Participant
        // Fetch notifications targeted for a role. Use this from client by passing user's role.
        [HttpGet("role/{role}")]
        public async Task<IActionResult> GetNotificationsByRole(string role)
        {
            // If role is "All" or empty => return all
            if (string.IsNullOrWhiteSpace(role) || role.ToLower() == "all")
            {
                var all = await _db.Notifications.OrderByDescending(n => n.NotifID).ToListAsync();
                return Ok(all);
            }

            var list = await _db.Notifications
                .Where(n => n.Role == role)
                .OrderByDescending(n => n.NotifID)
                .ToListAsync();

            return Ok(list);
        }

        
            

       
    }
}
