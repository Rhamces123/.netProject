using MauiAppproject.Models;
using MauiAppproject.Services;

namespace MauiAppproject
{
    public partial class LoginPage : ContentPage
    {
        private string? _generatedVerificationCode;
        private bool _isEmailVerified = false;

        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnForgotPasswordTapped(object? sender, TappedEventArgs e)
        {
            await Navigation.PushAsync(new ForgotPasswordPage());
        }

        private void OnLoginTabClicked(object? sender, EventArgs e)
        {
            LoginTabBtn.BackgroundColor = Color.FromArgb("#FF9800");
            LoginTabBtn.TextColor = Colors.White;
            LoginTabBtn.BorderColor = Colors.Transparent;

            SignUpTabBtn.BackgroundColor = Colors.Transparent;
            SignUpTabBtn.TextColor = Color.FromArgb("#666");
            SignUpTabBtn.BorderColor = Color.FromArgb("#FF9800");

            LoginFrame.IsVisible = true;
            SignUpForm.IsVisible = false;
            MessageLabel.Text = string.Empty;
        }

        private void OnSignUpTabClicked(object? sender, EventArgs e)
        {
            SignUpTabBtn.BackgroundColor = Color.FromArgb("#FF9800");
            SignUpTabBtn.TextColor = Colors.White;
            SignUpTabBtn.BorderColor = Colors.Transparent;

            LoginTabBtn.BackgroundColor = Colors.Transparent;
            LoginTabBtn.TextColor = Color.FromArgb("#666");
            LoginTabBtn.BorderColor = Color.FromArgb("#FF9800");

            SignUpForm.IsVisible = true;
            LoginFrame.IsVisible = false;
            MessageLabel.Text = string.Empty;

            // Show verification UI when switching to sign up tab
            VerificationLabel.IsVisible = true;
            VerificationGrid.IsVisible = true;
            _isEmailVerified = false;
        }

        private async void OnSendVerificationCodeClicked(object? sender, EventArgs e)
        {
            try
            {
                var email = SignUpEmailEntry.Text?.Trim();

                if (string.IsNullOrWhiteSpace(email))
                {
                    MessageLabel.Text = "Please enter your email first.";
                    MessageLabel.TextColor = Colors.Red;
                    return;
                }

                // Simple email validation
                if (!email.Contains("@") || !email.Contains("."))
                {
                    MessageLabel.Text = "Please enter a valid email address.";
                    MessageLabel.TextColor = Colors.Red;
                    return;
                }

                // Disable send button while sending
                SendCodeBtn.IsEnabled = false;
                SendCodeBtn.Text = "Sending...";

                // Generate and send verification code
                var emailService = new EmailService();
                _generatedVerificationCode = await emailService.SendVerificationCodeAsync(email);

                // Show success message
                VerificationMessageLabel.Text = "Verification code sent! Check your email.";
                VerificationMessageLabel.TextColor = Colors.Green;
                VerificationMessageLabel.IsVisible = true;

                // Change button to resend
                SendCodeBtn.Text = "Resend";
                SendCodeBtn.BackgroundColor = Color.FromArgb("#757575");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Email Verification ERROR] {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"[Email Verification INNER] {ex.InnerException?.Message}");
                
                // Show specific error message
                string errorMsg = ex.Message;
                if (ex.InnerException != null)
                {
                    errorMsg += $" ({ex.InnerException.Message})";
                }
                
                MessageLabel.Text = $"Error: {errorMsg}";
                MessageLabel.TextColor = Colors.Red;
                VerificationMessageLabel.IsVisible = false;
                
                // Reset button
                SendCodeBtn.Text = "Send Code";
                SendCodeBtn.BackgroundColor = Color.FromArgb("#2196F3");
            }
            finally
            {
                SendCodeBtn.IsEnabled = true;
            }
        }

        private bool VerifyCode()
        {
            var enteredCode = VerificationCodeEntry.Text?.Trim();
            
            if (string.IsNullOrWhiteSpace(enteredCode))
            {
                MessageLabel.Text = "Please enter the verification code.";
                MessageLabel.TextColor = Colors.Red;
                return false;
            }

            if (enteredCode != _generatedVerificationCode)
            {
                MessageLabel.Text = "Invalid verification code. Please try again.";
                MessageLabel.TextColor = Colors.Red;
                return false;
            }

            return true;
        }

        private async void OnLoginClicked(object? sender, EventArgs e)
        {
            try
            {
                var email = LoginEmailEntry.Text?.Trim();
                var password = LoginPasswordEntry.Text;

                System.Diagnostics.Debug.WriteLine($"[Login] Attempting login for email: {email}");

                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    MessageLabel.Text = "Please enter email and password.";
                    return;
                }

                await UserService.Instance.InitAsync();
                var user = await UserService.Instance.LoginAsync(email, password);
                if (user != null)
                {
                    System.Diagnostics.Debug.WriteLine($"[Login] Success for userId: {user.Id}");
                    Preferences.Set("LoggedInUserId", user.Id);
                    Preferences.Set("LoggedInUserEmail", user.Email);
                    MessageLabel.Text = string.Empty;
                    Application.Current!.MainPage = new AppShell();
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("[Login] Failed: user not found or password mismatch");
                    MessageLabel.Text = "Invalid email or password.";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Login ERROR] {ex.Message}");
                MessageLabel.Text = "Login failed. Try again.";
            }
        }

        private async void OnSignUpClicked(object? sender, EventArgs e)
        {
            try
            {
                var name = SignUpNameEntry.Text?.Trim();
                var email = SignUpEmailEntry.Text?.Trim();
                var phone = SignUpPhoneEntry.Text?.Trim();
                var password = SignUpPasswordEntry.Text;

                System.Diagnostics.Debug.WriteLine($"[SignUp] Attempting registration for email: {email}");

                if (string.IsNullOrWhiteSpace(name) ||
                    string.IsNullOrWhiteSpace(email) ||
                    string.IsNullOrWhiteSpace(phone) ||
                    string.IsNullOrWhiteSpace(password))
                {
                    MessageLabel.Text = "All fields are required.";
                    return;
                }

                if (password.Length < 6)
                {
                    MessageLabel.Text = "Password must be at least 6 characters.";
                    return;
                }

                // Verify email verification code
                if (string.IsNullOrWhiteSpace(_generatedVerificationCode))
                {
                    MessageLabel.Text = "Please request a verification code first.";
                    MessageLabel.TextColor = Colors.Red;
                    return;
                }

                if (!VerifyCode())
                {
                    return; // Verification failed
                }

                await UserService.Instance.InitAsync();
                var newUser = new User
                {
                    FullName = name,
                    Email = email,
                    Phone = phone,
                    PasswordHash = User.HashPassword(password)
                };

                System.Diagnostics.Debug.WriteLine($"[SignUp] Hashed password length: {newUser.PasswordHash.Length}");

                var created = await UserService.Instance.RegisterAsync(newUser);
                if (created != null)
                {
                    System.Diagnostics.Debug.WriteLine($"[SignUp] Success for userId: {created.Id}");
                    
                    // Clear form fields
                    SignUpNameEntry.Text = string.Empty;
                    SignUpEmailEntry.Text = string.Empty;
                    SignUpPhoneEntry.Text = string.Empty;
                    SignUpPasswordEntry.Text = string.Empty;
                    VerificationCodeEntry.Text = string.Empty;
                    
                    // Reset verification
                    _generatedVerificationCode = null;
                    _isEmailVerified = false;
                    VerificationLabel.IsVisible = false;
                    VerificationGrid.IsVisible = false;
                    VerificationMessageLabel.IsVisible = false;
                    SendCodeBtn.Text = "Send Code";
                    SendCodeBtn.BackgroundColor = Color.FromArgb("#2196F3");
                    
                    // Show success message and switch to login tab
                    MessageLabel.Text = "Account created successfully! Please log in.";
                    MessageLabel.TextColor = Colors.Green;
                    
                    // Switch to login tab
                    OnLoginTabClicked(null, EventArgs.Empty);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("[SignUp] Failed: email already exists or insert failed");
                    MessageLabel.Text = "Email already registered.";
                    MessageLabel.TextColor = Colors.Red;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SignUp ERROR] {ex.Message}");
                MessageLabel.Text = "Sign up failed. Try again.";
            }
        }
    }
}
