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

        [Route("api/mail/create")]
        public async Task<IActionResult> CreateMail(ICreateMailRequest request)
        {
            if (request is null)
                return BadRequest();

            await _emailService.ProcessEmail(request);

            return Ok();
        }
    }
}
