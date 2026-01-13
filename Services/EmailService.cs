using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace PhoneStoreAPI.Services
{
    public interface IEmailService { Task SendEmailAsync(string email, string subject, string htmlMessage); }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;
        public EmailService(IConfiguration config) => _config = config;

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var emailMessage = new MimeMessage();
            // LƯU Ý: Thay email của bạn vào đây
            emailMessage.From.Add(new MailboxAddress("UNCOVER Store", "your-email@gmail.com"));
            emailMessage.To.Add(new MailboxAddress("", email));
            emailMessage.Subject = subject;
            emailMessage.Body = new TextPart("html") { Text = htmlMessage };

            // Sửa lỗi Ambiguous bằng cách chỉ định rõ namespace của MailKit
            using var client = new MailKit.Net.Smtp.SmtpClient();

            try
            {
                // Thay "your-app-password" bằng mật khẩu ứng dụng 16 ký tự của Google
                await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync("your-email@gmail.com", "your-app-password");
                await client.SendAsync(emailMessage);
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi gửi mail: " + ex.Message);
            }
        }
    }
}