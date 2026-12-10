using AnseremTest.Models;

namespace AnseremTest.Repository
{
    public interface IEmailRepository
    {
        Dictionary<string, Mail.DomainRules> GetDomainsRules(IEnumerable<string> domains);
    }
}
