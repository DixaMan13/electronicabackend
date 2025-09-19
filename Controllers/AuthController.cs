using electronica.Data;
using electronica.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace electronica.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ElectronicaDbContext _db;
        private readonly IConfiguration _config;

        public AuthController(ElectronicaDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            // 1. check user
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
            if (user == null || user.Password != request.Password)
                return Unauthorized(new { message = "Invalid username or password" });

            // 2. allow only Participants
            if (user.Role != "Participant")
                return Unauthorized(new { message = "Only participants can log in" });

            // 3. find participant profile
            var participant = await _db.Participants.FirstOrDefaultAsync(p => p.UserId == user.UserId);
            if (participant == null)
                return Unauthorized(new { message = "Participant profile not found" });

            // 4. create claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, "Participant"),
                new Claim("ParticipantId", participant.ParticipantId.ToString())
            };

            // 5. generate JWT
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                participantId = participant.ParticipantId,
                name = participant.Name
            });
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
