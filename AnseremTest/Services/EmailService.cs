using AnseremTest.Models;
using AnseremTest.Repository;
using System.Net.Mail;

namespace AnseremTest.Services
{
    public class EmailService : IEmailService
    {
        private readonly IEmailRepository _emailRepository;
        private readonly IEmailPublisher _emailPublisher;

        public EmailService(IEmailRepository emailRepository, IEmailPublisher emailPublisher)
        {
            if (emailRepository is null)
                throw new ArgumentNullException("emailRepository");
            if (emailPublisher is null)
                throw new ArgumentNullException("emailPublisher");

            _emailRepository = emailRepository;
            _emailPublisher = emailPublisher;
        }

        public async Task<Mail> ProcessEmail(ICreateMailRequest request)
        {
            if (request is null)
                throw new ArgumentNullException("request");

            var toAddresses = ParseAddresses(request.To, "To");
            var copyAddresses = ParseAddresses(request.Copy, "Copy");

            // Исключения проверяем по получателям из исходного письма.
            var originalRecipients = toAddresses.Concat(copyAddresses).ToList();
            var domains = originalRecipients.Select(address => address.Host.ToLowerInvariant()).Distinct().ToList();
            var domainRules = _emailRepository.GetDomainsRules(domains);

            foreach (var rule in domainRules.Values)
            {
                var hasExclude = false;
                foreach (var excludedAddress in rule.DisabledAdresses) //проверяем наличие ненужных
                {
                    if (ContainsAddress(originalRecipients, excludedAddress))
                    {
                        hasExclude = true;
                        break;
                    }
                }

                if (hasExclude) //при наличии исключаем
                {
                    var remainingAddresses = new List<MailAddress>();
                    foreach (var address in copyAddresses)
                    {
                        if (!ContainsAddress(rule.EnabledAdresses, address))
                        {
                            remainingAddresses.Add(address);
                        }
                    }

                    copyAddresses = remainingAddresses;
                    continue;
                }

                foreach (var address in rule.EnabledAdresses) //добавляем нужных получателей
                {
                    if (!ContainsAddress(toAddresses, address) && !ContainsAddress(copyAddresses, address))
                    {
                        copyAddresses.Add(address);
                    }
                }
            }

            var result = new Mail
            {
                To = request.To,
                Copy = FormatAddresses(copyAddresses),
                From = request.From,
                BlindCopy = request.BlindCopy,
                Title = request.Title,
                Body = request.Body,
                CopyDomainRules = domainRules
            };

            await _emailPublisher.PublishAsync(result);
            return result;
        }

        private static List<MailAddress> ParseAddresses(string? value, string parameterName)
        {
            var addresses = new List<MailAddress>();
            if (string.IsNullOrWhiteSpace(value))
            {
                return addresses;
            }

            var parts = value.Split(';', StringSplitOptions.RemoveEmptyEntries);
            foreach (var rawPart in parts)
            {
                var part = rawPart.Trim();
                if (part.Length == 0)
                {
                    continue;
                }

                if (!MailAddress.TryCreate(part, out var address))
                {
                    throw new ArgumentException($"Некорректный почтовый адрес: {part}", parameterName);
                }

                addresses.Add(address);
            }

            return addresses;
        }

        private static bool ContainsAddress(List<MailAddress> addresses, MailAddress candidate)
        {
            foreach (var address in addresses)
            {
                if (string.Equals(address.Address, candidate.Address, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static string FormatAddresses(List<MailAddress> addresses)
        {
            if (addresses.Count == 0)
            {
                return string.Empty;
            }

            if (addresses.Count == 1)
            {
                return addresses[0].Address;
            }

            return string.Join("; ", addresses.Select(address => address.Address)) + ";";
        }
    }
}
