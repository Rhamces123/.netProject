using MauiAppproject.Services;
using System.Threading.Tasks;

namespace MauiAppproject.Examples
{
    /// <summary>
    /// Example of how to use EmailService from ForgotPasswordPage button click
    /// </summary>
    public class EmailServiceExample
    {
        /// <summary>
        /// Example: Send verification code when user clicks "Send Code" button
        /// </summary>
        public async Task SendVerificationCodeFromButton_Click()
        {
            string userEmail = "user@example.com"; // Get from EmailEntry.Text
            
            try
            {
                // Call the EmailService to generate and send verification code
                var emailService = new EmailService();
                string verificationCode = await emailService.SendVerificationCodeAsync(userEmail);
                
                // The method returns the generated code for verification later
                // Store it temporarily for comparison when user enters the code
                // For example: _generatedCode = verificationCode;
                
                // Show success message to user
                // MessageLabel.Text = $"Verification code sent to {userEmail}. Please check your inbox.";
                
                System.Diagnostics.Debug.WriteLine($"Code sent: {verificationCode}");
            }
            catch (System.InvalidOperationException ex)
            {
                // Handle specific errors
                if (ex.Message.Contains("authentication"))
                {
                    // MessageLabel.Text = "Email configuration error. Please contact support.";
                }
                else if (ex.Message.Contains("SMTP"))
                {
                    // MessageLabel.Text = "Unable to send email. Please try again later.";
                }
                else
                {
                    // MessageLabel.Text = "Failed to send verification code.";
                }
                
                System.Diagnostics.Debug.WriteLine($"Email error: {ex.Message}");
            }
            catch (System.Exception ex)
            {
                // Handle unexpected errors
                // MessageLabel.Text = "An error occurred. Please try again.";
                System.Diagnostics.Debug.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Example: Verify the code entered by user
        /// </summary>
        public bool VerifyUserCode(string enteredCode, string expectedCode)
        {
            return enteredCode == expectedCode;
        }
    }
}
