using AnseremTest.Models;
using AnseremTest.Repository;
using AnseremTest.Services;
using Xunit;

namespace WebApiTests
{
    public class EmailServiceTests
    {
        [Fact]
        public async Task AddsCopyAddress()
        {
            var publisher = new TestPublisher();
            var service = new EmailService(new EmailRepository(), publisher);
            var request = new CreateMailRequest
            {
                To = "user@example.com",
                Copy = "employee@alfa.com"
            };

            await service.ProcessEmail(request);

            var result = publisher.Mail;
            Assert.NotNull(result);
            Assert.Equal(request.To, result.To);
            Assert.Equal("employee@alfa.com; v.vladislavovich@alfa.com;", result.Copy);
        }

        [Fact]
        public async Task RemovesCopyAddressesOnException()
        {
            var publisher = new TestPublisher();
            var service = new EmailService(new EmailRepository(), publisher);
            var request = new CreateMailRequest
            {
                To = "employee@tbank.ru",
                Copy = "i.ivanov@tbank.ru; t.tbankovich@tbank.ru; manager@example.com; v.veronickovna@tbank.ru;"
            };

            await service.ProcessEmail(request);

            var result = publisher.Mail;
            Assert.NotNull(result);
            Assert.Equal("i.ivanov@tbank.ru; manager@example.com;", result.Copy);
        }

        [Fact]
        public async Task DoesNotChangeMailWithoutRules()
        {
            var publisher = new TestPublisher();
            var service = new EmailService(new EmailRepository(), publisher);
            var request = new CreateMailRequest
            {
                To = "user@example.com",
                Copy = "manager@example.com"
            };

            await service.ProcessEmail(request);

            var result = publisher.Mail;
            Assert.NotNull(result);
            Assert.Equal(request.To, result.To);
            Assert.Equal(request.Copy, result.Copy);
        }

        [Fact]
        public async Task DoesNotAddDuplicates()
        {
            var publisher = new TestPublisher();
            var service = new EmailService(new EmailRepository(), publisher);
            var request = new CreateMailRequest
            {
                To = "t.tbankovich@tbank.ru",
                Copy = "v.veronickovna@tbank.ru"
            };

            await service.ProcessEmail(request);

            var result = publisher.Mail;
            Assert.NotNull(result);
            Assert.Equal(request.To, result.To);
            Assert.Equal("v.veronickovna@tbank.ru", result.Copy);
        }

        [Fact]
        public async Task ProcessesMultipleDomains()
        {
            var publisher = new TestPublisher();
            var service = new EmailService(new EmailRepository(), publisher);
            var request = new CreateMailRequest
            {
                To = "i.ivanov@tbank.ru; employee@alfa.com;",
                Copy = "t.tbankovich@tbank.ru; manager@example.com; v.veronickovna@tbank.ru;"
            };

            await service.ProcessEmail(request);

            var result = publisher.Mail;
            Assert.NotNull(result);
            Assert.Equal("manager@example.com; v.vladislavovich@alfa.com;", result.Copy);
        }

        [Theory]
        [InlineData("broken@@alfa.com", "")]
        [InlineData("user@example.com", "broken@@alfa.com")]
        public async Task RejectsInvalidAddress(string to, string copy)
        {
            var publisher = new TestPublisher();
            var service = new EmailService(new EmailRepository(), publisher);
            var request = new CreateMailRequest
            {
                To = to,
                Copy = copy
            };

            await Assert.ThrowsAsync<ArgumentException>(() => service.ProcessEmail(request));

            Assert.Null(publisher.Mail);
        }

        private class TestPublisher : IEmailPublisher
        {
            public Mail? Mail { get; private set; }

            public Task PublishAsync(Mail mail)
            {
                Mail = mail;
                return Task.CompletedTask;
            }
        }
    }
}
