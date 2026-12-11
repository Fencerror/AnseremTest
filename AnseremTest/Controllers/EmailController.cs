using Microsoft.AspNetCore.Mvc;
using AnseremTest.Models;
using AnseremTest.Services;

namespace AnseremTest.Controllers
{
    public class EmailController : Controller
    {
        private readonly IEmailService _emailService;

        public EmailController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpPost("api/mail/create")]
        public async Task<IActionResult> CreateMail([FromBody] CreateMailRequest? request)
        {
            if (request is null)
            {
                return BadRequest();
            }

            try
            {
                var result = await _emailService.ProcessEmail(request);

                return Ok(result);
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new { error = exception.Message });
            }
        }
    }
}
