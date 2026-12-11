using AnseremTest.Models;

namespace AnseremTest.Services
{
    public class EmailPublisher : IEmailPublisher
    {
        private readonly ILogger<EmailPublisher> _logger;

        public EmailPublisher(ILogger<EmailPublisher> logger)
        {
            if (logger is null)
                throw new ArgumentNullException("logger");

            _logger = logger;
        }

        public Task PublishAsync(Mail mail)
        {
            if (mail is null)
                throw new ArgumentNullException("mail");

            // Заглушка RabbitMQ.
            _logger.LogInformation("RabbitMQ stub: To={To}; Copy={Copy}", mail.To, mail.Copy);
            return Task.CompletedTask;
        }
    }
}
