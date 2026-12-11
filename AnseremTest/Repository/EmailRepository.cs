using AnseremTest.Models;
using System.Net.Mail;
using WebApi.Repository;

namespace AnseremTest.Repository
{
    public class EmailRepository : BaseRepository, IEmailRepository
    {
        // Заглушка, данные хранятся в оперативной памяти.
        private readonly Dictionary<string, Mail.DomainRules> _domainRules = new(StringComparer.OrdinalIgnoreCase)
        {
            ["tbank.ru"] = new Mail.DomainRules
            {
                EnabledAdresses = new List<MailAddress>
                {
                    new MailAddress("t.tbankovich@tbank.ru"),
                    new MailAddress("v.veronickovna@tbank.ru")
                },
                DisabledAdresses = new List<MailAddress> { new MailAddress("i.ivanov@tbank.ru") }
            },
            ["alfa.com"] = new Mail.DomainRules
            {
                EnabledAdresses = new List<MailAddress> { new MailAddress("v.vladislavovich@alfa.com") },
                DisabledAdresses = new List<MailAddress>
                {
                    new MailAddress("s.sergeev@alfa.com"),
                    new MailAddress("a.andreev@alfa.com")
                }
            },
            ["vtb.ru"] = new Mail.DomainRules
            {
                EnabledAdresses = new List<MailAddress> { new MailAddress("a.aleksandrov@vtb.ru") },
                DisabledAdresses = new List<MailAddress>()
            }
        };


        public Dictionary<string, Mail.DomainRules> GetDomainsRules(List<string> domains)
        {
            if (domains is null)
                throw new ArgumentNullException("domains is null");

            var query = _domainRules.Where(rule => domains.Contains(rule.Key));

            return query.ToDictionary(
                rule => rule.Key,
                rule => new Mail.DomainRules
                {
                    EnabledAdresses = new List<MailAddress>(rule.Value.EnabledAdresses),
                    DisabledAdresses = new List<MailAddress>(rule.Value.DisabledAdresses)
                },
                StringComparer.OrdinalIgnoreCase);
        }
    }
}