using MailKit.Net.Smtp;
using MimeKit;
 
namespace CelebrationPortal.API.Helpers
{
    public class MailService
    {
        private readonly IConfiguration _config;
 
        public MailService(IConfiguration config)
        {
            _config = config;
        }
 
        public async Task SendMailAsync(string toEmail, string subject, string body)
        {
            if (string.IsNullOrWhiteSpace(toEmail))
                throw new ArgumentException("Recipient email is required");
 
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("🎉 HappyDesk Portal", _config["Smtp:FromEmail"]));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = subject;
 
            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = body,
                TextBody = StripHtml(body) 
            };
            message.Body = bodyBuilder.ToMessageBody();
 
            using var client = new SmtpClient();
            try
            {
                var port = int.Parse(_config["Smtp:Port"] ?? "587"); 
 
                await client.ConnectAsync(_config["Smtp:Host"], port, false);
                await client.AuthenticateAsync(_config["Smtp:Username"], _config["Smtp:Password"]);
                await client.SendAsync(message);
            }
            finally
            {
                await client.DisconnectAsync(true);
            }
        }
 
        private string StripHtml(string html)
        {
            return System.Text.RegularExpressions.Regex.Replace(html, "<.*?>", string.Empty);
        }
    }
}
 