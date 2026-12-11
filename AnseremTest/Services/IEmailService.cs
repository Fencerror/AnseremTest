using AnseremTest.Models;

namespace AnseremTest.Services
{
    public interface IEmailService
    {
        Task<Mail> ProcessEmail(ICreateMailRequest request);
    }
}
