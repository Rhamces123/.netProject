using MauiAppproject.Models;
using MauiAppproject.Services;

namespace MauiAppproject
{
    public partial class ForgotPasswordPage : ContentPage
    {
        private User? _user;
        private string _generatedCode = string.Empty;

        public ForgotPasswordPage()
        {
            InitializeComponent();
        }

        private async void OnSendCodeClicked(object? sender, EventArgs e)
        {
            try
            {
                var email = EmailEntry.Text?.Trim();
                if (string.IsNullOrWhiteSpace(email))
                {
                    MessageLabel.Text = "Please enter your email.";
                    return;
                }

                await UserService.Instance.InitAsync();
                _user = await UserService.Instance.GetUserByEmailAsync(email);
                if (_user == null)
                {
                    MessageLabel.Text = "No account found with this email.";
                    return;
                }

                // Generate and send verification code via email
                string verificationCode;
                try
                {
                    var emailService = new EmailService();
                    verificationCode = await emailService.SendVerificationCodeAsync(email);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[ForgotPassword ERROR] Failed to send email: {ex.Message}");
                    MessageLabel.TextColor = Colors.Red;
                    MessageLabel.Text = "Failed to send verification code. Please try again.";
                    return;
                }

                _generatedCode = verificationCode;

                // Show verification UI
                VerificationFrame.IsVisible = true;
                SendCodeBtn.IsVisible = false;
                VerifyCodeBtn.IsVisible = true;
                MessageLabel.TextColor = Colors.Green;
                MessageLabel.Text = $"Verification code sent to {email}. Please check your inbox.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ForgotPassword ERROR] OnSendCodeClicked: {ex.Message}");
                MessageLabel.TextColor = Colors.Red;
                MessageLabel.Text = "Failed to send verification code.";
            }
        }

        private async void OnVerifyCodeClicked(object? sender, EventArgs e)
        {
            try
            {
                var code = CodeEntry.Text?.Trim();
                if (string.IsNullOrWhiteSpace(code))
                {
                    MessageLabel.TextColor = Colors.Red;
                    MessageLabel.Text = "Please enter the verification code.";
                    return;
                }

                if (code != _generatedCode)
                {
                    MessageLabel.TextColor = Colors.Red;
                    MessageLabel.Text = "Invalid verification code.";
                    return;
                }

                // Show new password UI
                NewPasswordFrame.IsVisible = true;
                VerifyCodeBtn.IsVisible = false;
                ResetPasswordBtn.IsVisible = true;
                MessageLabel.TextColor = Colors.Green;
                MessageLabel.Text = "Code verified. Please enter your new password.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ForgotPassword ERROR] OnVerifyCodeClicked: {ex.Message}");
                MessageLabel.TextColor = Colors.Red;
                MessageLabel.Text = "Failed to verify code.";
            }
        }

        private async void OnResetPasswordClicked(object? sender, EventArgs e)
        {
            try
            {
                var newPassword = NewPasswordEntry.Text;
                if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
                {
                    MessageLabel.TextColor = Colors.Red;
                    MessageLabel.Text = "Password must be at least 6 characters.";
                    return;
                }

                if (_user == null)
                {
                    MessageLabel.TextColor = Colors.Red;
                    MessageLabel.Text = "User session lost. Please start over.";
                    return;
                }

                // Update password
                _user.PasswordHash = User.HashPassword(newPassword);
                await UserService.Instance.UpdateUserAsync(_user);

                MessageLabel.TextColor = Colors.Green;
                MessageLabel.Text = "Password reset successfully! Redirecting to login...";
                await Task.Delay(2000);

                // Navigate back to login
                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ForgotPassword ERROR] OnResetPasswordClicked: {ex.Message}");
                MessageLabel.TextColor = Colors.Red;
                MessageLabel.Text = "Failed to reset password.";
            }
        }
    }
}
