using AnseremTest.Models;

namespace AnseremTest.Services
{
    public interface IEmailService
    {
        Task ProcessEmail(ICreateMailRequest request);
    }
}
