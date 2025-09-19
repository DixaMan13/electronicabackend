using electronica.Data;
using electronica.Dtos;
using electronica.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Threading.Tasks;

namespace electronica.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FeedbackController : ControllerBase
    {
        private readonly ElectronicaDbContext _db;
        private readonly ILogger<FeedbackController> _logger;

        public FeedbackController(ElectronicaDbContext db, ILogger<FeedbackController> logger)
        {
            _db = db;
            _logger = logger;
        }

        // POST: api/feedback
        // Create a new feedback entry
        
        // GET: api/feedback/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetFeedbackById(int id)
        {
            var fb = await _db.Feedbacks.FindAsync(id);
            if (fb == null) return NotFound();
            return Ok(fb);
        }

        // GET: api/feedback/event/5
        [HttpGet("event/{eventId:int}")]
        public async Task<IActionResult> GetFeedbackByEvent(int eventId)
        {
            var list = await _db.Feedbacks
                .Where(f => f.EventID == eventId)
                .OrderByDescending(f => f.FeedBackID)
                .ToListAsync();

            return Ok(list);
        }


        

    [Authorize(Roles = "Participant")]
    [HttpPost]
    public async Task<IActionResult> CreateFeedback([FromBody] FeedbackCreateDto dto)
    {
        var participantId = User.FindFirst("ParticipantId")?.Value;
        if (participantId == null) return Unauthorized();

        var feedback = new Feedback
        {
            EventID = dto.EventID,
            ParticipantID = int.Parse(participantId),
            Question = dto.Question,
            Answer = dto.Answer,
            Rating = dto.Rating
        };

        _db.Feedbacks.Add(feedback);
        await _db.SaveChangesAsync();

        return Ok(feedback);
    }




}
}
