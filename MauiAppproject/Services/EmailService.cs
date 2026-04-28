using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace MauiAppproject.Services
{
    public class EmailService
    {
        public async Task<string> SendVerificationCodeAsync(string userEmail)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[EmailService] Starting email send to: {userEmail}");

                // Generate 6-digit code
                Random random = new Random();
                string code = random.Next(100000, 999999).ToString();

                System.Diagnostics.Debug.WriteLine($"[EmailService] Generated code: {code}");

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("Emergency Portal", "shirochan1106@gmail.com"));
                message.To.Add(MailboxAddress.Parse(userEmail));
                message.Subject = "Password Reset Verification Code";

                message.Body = new TextPart("plain")
                {
                    Text = $"Your password reset code is: {code}"
                };

                System.Diagnostics.Debug.WriteLine("[EmailService] Connecting to SMTP server...");

                using (var smtp = new SmtpClient())
                {
                    // Enable SSL/TLS
                    smtp.ServerCertificateValidationCallback = (s, c, h, e) => true;

                    await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);

                    System.Diagnostics.Debug.WriteLine("[EmailService] Connected to SMTP server");

                    // Use Gmail + App Password
                    await smtp.AuthenticateAsync("shirochan1106@gmail.com", "wwgu ohzd ppgx clyu");

                    System.Diagnostics.Debug.WriteLine("[EmailService] Authenticated successfully");

                    await smtp.SendAsync(message);

                    System.Diagnostics.Debug.WriteLine("[EmailService] Email sent successfully");

                    await smtp.DisconnectAsync(true);
                }

                return code;
            }
            catch (AuthenticationException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[EmailService] Authentication Error: {ex.Message}");
                throw new Exception("Gmail authentication failed. Please check the app password.", ex);
            }
            catch (SmtpCommandException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[EmailService] SMTP Command Error: {ex.Message}");
                throw new Exception("SMTP command failed. Check Gmail settings.", ex);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[EmailService] General Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"[EmailService] Stack Trace: {ex.StackTrace}");
                throw new Exception($"Failed to send email: {ex.Message}", ex);
            }
        }
    }
}
