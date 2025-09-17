using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EmailController : ControllerBase
{
    private readonly EmailService _emailService;

    public EmailController()
    {
        _emailService = new EmailService(); // You can also use Dependency Injection for better practice
    }

    [HttpPost("Mail for feedback")]
    public async Task<IActionResult> RegisterUser([FromBody] UserRegistrationRequest request)
    {
        // Logic to register the user goes here
        // ...

        // After successful registration, send a welcome email
        await _emailService.SendEmailAsync(request.Email, "Hello!", "<h1>Thank you for attending the course! Please click on this link to provide your feedback : LINK TO USER LOGIN </h1>");

        return Ok("Feedback mail sent to participant.");
    }
}

public class UserRegistrationRequest
{
    public string Email { get; set; }
    // Add other registration fields as needed
}
