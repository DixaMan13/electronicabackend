using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using electronica.Models;
using electronica.Data;

namespace electronica.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {

        private readonly ElectronicaDbContext _context;

        public NotificationController(ElectronicaDbContext context)
        {
            _context = context;
        }

        [HttpPost("enroll")]
        public async Task<IActionResult> EnrollParticipant(int eventId, int participantId)
        {
            // Your enrollment logic here...

            // Create notification for Admin, to be added in enrollment of new course api(admin)
            var notification = new Notification
            {
                Subject = "New Enrollment",
                Message = $"Participant {participantId} enrolled for event {eventId}.",
                Role = "Admin"
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            return Ok("Enrolled and notification sent.");
        }


        [HttpPost("create")]
        public async Task<IActionResult> CreateSpeaker(Speaker speaker)
        {
            // Save speaker logic...

            // to be added to the create speaker api(admin)
            var notification = new Notification
            {
                Subject = "Welcome to Electronica",
                Message = "Your speaker profile has been created. Please log in and update your details.",
                Role = "Speaker",
                //UserId = speaker.Id
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            return Ok("Speaker created and notified.");
        }

        [HttpPost("cancel")]
        public async Task<IActionResult> CancelEvent(int eventId, string reason)
        {
            // Cancel logic...

            // Notify participants and speakers, to be added to the cancellation of event api(admin)
            var participants = _context.Participants.Where(p => p.Events.Any(e => e.EventId == eventId)).ToList();
            var speakers = _context.Speakers.Where(s => s.Events.Any(e => e.EventId == eventId)).ToList();

            foreach (var user in participants)
            {
                _context.Notifications.Add(new Notification
                {
                    Subject = "Event Cancelled",
                    Message = $"Event {eventId} has been cancelled. Reason: {reason}",
                    Role = "Participant",
                    //UserId = user.Id
                });
            }

            foreach (var user in speakers)
            {
                _context.Notifications.Add(new Notification
                {
                    Subject = "Event Cancelled",
                    Message = $"Event {eventId} has been cancelled. Reason: {reason}",
                    Role = "Speaker",
                    //UserId = user.Id
                });
            }

            await _context.SaveChangesAsync();

            return Ok("Event cancelled and notifications sent.");
        }


    }

}


