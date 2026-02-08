using System;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace UserManagementApp.Services
{
    public class EmailService : IEmailService
    {
        public async Task SendVerificationEmailAsync(string email, string verificationLink)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("User Management", "noreply@usermanagement.com"));
                message.To.Add(new MailboxAddress("", email));
                message.Subject = "Verify Email";

                message.Body = new TextPart("html")
                {
                    Text = $"<p>Click to verify: <a href='{verificationLink}'>{verificationLink}</a></p>"
                };

                using var client = new SmtpClient();
                await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync("test@gmail.com", "password");
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch
            {
                Console.WriteLine($"Email link for {email}: {verificationLink}");
            }
        }
    }
}