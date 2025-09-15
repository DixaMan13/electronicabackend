using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using electronica.Data;
using electronica.Models;



    [ApiController]
    [Route("api/[controller]")]
    public class FeedbackController : ControllerBase
    {
        private readonly ElectronicaDbContext _context;

        public FeedbackController(ElectronicaDbContext context)
        {
            _context = context;
        }

        [HttpPost("submit")] // to be updated into participant's controller api
        public async Task<IActionResult> SubmitFeedback([FromBody] Feedback feedback)
        {
            _context.Feedbacks.Add(feedback);
            await _context.SaveChangesAsync();
            return Ok(feedback);
        }

        [HttpGet("event/{eventId}")] //to be updated into speaker's controller api
        public async Task<IActionResult> GetFeedbackForEvent(int eventId)
        {
            var feedbacks = await _context.Feedbacks
                .Where(f => f.EventId == eventId)
                .ToListAsync();
            return Ok(feedbacks);
        }
    


}
