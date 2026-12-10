using AnseremTest.Models;
using AnseremTest.Repository;

namespace AnseremTest.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailRepository _emailRepository;

        public EmailService (IEmailRepository emailRepository)
        {
            emailRepository = _emailRepository;
        }

        public async Task ProcessEmail(ICreateMailRequest request)
        {
            if (request is null)
                throw new ArgumentNullException("request is empty");
            var domains = new List<string>() { request.To, request.Copy};

            _emailRepository.GetDomainsRules(domains);

            if (request.To != string.Empty && domains.Count > 0)
            {

            }
        }
    }
}
