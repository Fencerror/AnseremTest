using System.Net.Mail;

namespace AnseremTest.Models
{
    public class Mail
    {
        public string To { get; set; }
        public string Copy { get; set; }
        public string From { get; set; }
        public string BlindCopy { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }

        public Dictionary<string, DomainRules> CopyDomainRules {get; set;}

        public struct DomainRules
        {
            public List<MailAddress> EnabledAdresses { get; set; }
            public List<MailAddress> DisabledAdresses { get; set; }
        }
    }
}
