using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using electronica.Data;
using electronica.Models;


namespace electronica.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Participant")]
    public class FeedbackController : ControllerBase
    {
        private readonly ElectronicaDbContext _context;

        public FeedbackController(ElectronicaDbContext context)
        {
            _context = context;
        }

        

        [HttpGet("event/{eventId}")]
        [Authorize(Roles = "Admin,Speaker")]
        public async Task<IActionResult> GetFeedbackForEvent(int eventId)
        {
            var feedbacks = await _context.Feedbacks
                .Where(f => f.EventId == eventId)
                .ToListAsync();
            return Ok(feedbacks);
        }

        [HttpPost("submit")]
        public async Task<IActionResult> SubmitFeedback([FromBody] List<Feedback> feedbackList)
        {
            if (feedbackList == null || !feedbackList.Any())
            {
                return BadRequest("Feedback list is empty.");
            }

            
            _context.Feedbacks.AddRange(feedbackList);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Feedback submitted successfully." });
        }

    }




}
