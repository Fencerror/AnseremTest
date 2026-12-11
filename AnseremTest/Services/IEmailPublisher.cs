using AnseremTest.Models;

namespace AnseremTest.Services
{
    public interface IEmailPublisher
    {
        Task PublishAsync(Mail mail);
    }
}
