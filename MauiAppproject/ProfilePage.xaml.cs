using MauiAppproject.Models;
using MauiAppproject.Services;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.ApplicationModel.Communication;

namespace MauiAppproject
{
    public partial class ProfilePage : ContentPage
    {
        private User? _currentUser;

        public ProfilePage()
        {
            InitializeComponent();
            LoadUserProfile();
        }

        private async void LoadUserProfile()
        {
            try
            {
                var userId = Preferences.Get("LoggedInUserId", -1);
                if (userId == -1)
                {
                    await DisplayAlert("Session Expired", "Please log in again.", "OK");
                    Application.Current!.MainPage = new LoginPage();
                    return;
                }

                _currentUser = await UserService.Instance.GetUserByIdAsync(userId);
                if (_currentUser != null)
                {
                    FullNameLabel.Text = _currentUser.FullName;
                    EmailLabel.Text = _currentUser.Email;
                    FullNameEntry.Text = _currentUser.FullName;
                    EmailEntry.Text = _currentUser.Email;
                    PhoneEntry.Text = _currentUser.Phone;

                    // Load profile image if exists
                    if (!string.IsNullOrWhiteSpace(_currentUser.ProfileImagePath) && File.Exists(_currentUser.ProfileImagePath))
                    {
                        ProfileImage.Source = ImageSource.FromFile(_currentUser.ProfileImagePath);
                        DeleteImageBtn.IsVisible = true;
                    }
                    else
                    {
                        ProfileImage.Source = "profile_placeholder.png";
                        DeleteImageBtn.IsVisible = false;
                    }

                    // Load stats
                    var totalReports = await ReportServicePro.Instance.GetReportsAsync();
                    var userReports = totalReports.Count(); // Simplified; you could filter by user later
                    ReportsCountLabel.Text = userReports.ToString();
                    MemberSinceLabel.Text = _currentUser.CreatedAt.ToString("MMM yyyy");
                }
                else
                {
                    MessageLabel.Text = "Failed to load profile.";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ProfilePage ERROR] LoadUserProfile: {ex.Message}");
                MessageLabel.Text = "Error loading profile.";
            }
        }

        private async void OnSaveClicked(object? sender, EventArgs e)
        {
            try
            {
                if (_currentUser == null)
                {
                    MessageLabel.Text = "No user loaded.";
                    return;
                }

                var name = FullNameEntry.Text?.Trim();
                var email = EmailEntry.Text?.Trim();
                var phone = PhoneEntry.Text?.Trim();

                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(phone))
                {
                    MessageLabel.Text = "All fields are required.";
                    return;
                }

                // Check duplicate email if changed
                if (email != _currentUser.Email)
                {
                    var existing = await UserService.Instance.GetUserByEmailAsync(email);
                    if (existing != null && existing.Id != _currentUser.Id)
                    {
                        MessageLabel.Text = "Email already in use.";
                        return;
                    }
                }

                _currentUser.FullName = name;
                _currentUser.Email = email;
                _currentUser.Phone = phone;

                await UserService.Instance.UpdateUserAsync(_currentUser);
                FullNameLabel.Text = name;
                EmailLabel.Text = email;
                MessageLabel.Text = "Profile updated.";
                await Task.Delay(2000);
                MessageLabel.Text = string.Empty;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ProfilePage ERROR] OnSaveClicked: {ex.Message}");
                MessageLabel.Text = "Failed to update profile.";
            }
        }

        private async void OnLogoutClicked(object? sender, EventArgs e)
        {
            var confirm = await DisplayAlert("Logout", "Are you sure you want to logout?", "Logout", "Cancel");
            if (confirm)
            {
                Preferences.Remove("LoggedInUserId");
                Preferences.Remove("LoggedInUserEmail");
                Application.Current!.MainPage = new LoginPage();
            }
        }

        private async void OnProfileImageTapped(object? sender, TappedEventArgs e)
        {
            try
            {
                var action = await DisplayActionSheet("Profile Picture", "Cancel", null, "Take Photo", "Choose from Gallery");
                if (action == "Take Photo")
                {
                    await TakePhotoAsync();
                }
                else if (action == "Choose from Gallery")
                {
                    await PickPhotoAsync();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ProfilePage ERROR] OnProfileImageTapped: {ex.Message}");
                await DisplayAlert("Error", "Unable to open photo options.", "OK");
            }
        }

        private async Task TakePhotoAsync()
        {
            try
            {
                // Request camera permission
                var cameraStatus = await Permissions.CheckStatusAsync<Permissions.Camera>();
                if (cameraStatus != PermissionStatus.Granted)
                {
                    cameraStatus = await Permissions.RequestAsync<Permissions.Camera>();
                    if (cameraStatus != PermissionStatus.Granted)
                    {
                        await DisplayAlert("Permission Denied", "Camera permission is required to take a photo.", "OK");
                        return;
                    }
                }

                // Request storage permission
                var storageStatus = await Permissions.CheckStatusAsync<Permissions.StorageRead>();
                if (storageStatus != PermissionStatus.Granted)
                {
                    storageStatus = await Permissions.RequestAsync<Permissions.StorageRead>();
                    if (storageStatus != PermissionStatus.Granted)
                    {
                        await DisplayAlert("Permission Denied", "Storage permission is required to save photos.", "OK");
                        return;
                    }
                }

                if (MediaPicker.Default.IsCaptureSupported)
                {
                    var photo = await MediaPicker.Default.CapturePhotoAsync();
                    if (photo != null)
                    {
                        await SaveProfileImageAsync(photo);
                    }
                }
                else
                {
                    await DisplayAlert("Not Supported", "Camera is not available on this device.", "OK");
                }
            }
            catch (PermissionException)
            {
                await DisplayAlert("Permission Denied", "Camera or storage permission is required.", "OK");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ProfilePage ERROR] TakePhotoAsync: {ex.Message}");
                await DisplayAlert("Error", "Unable to take photo.", "OK");
            }
        }

        private async Task PickPhotoAsync()
        {
            try
            {
                // Request storage permission
                var storageStatus = await Permissions.CheckStatusAsync<Permissions.StorageRead>();
                if (storageStatus != PermissionStatus.Granted)
                {
                    storageStatus = await Permissions.RequestAsync<Permissions.StorageRead>();
                    if (storageStatus != PermissionStatus.Granted)
                    {
                        await DisplayAlert("Permission Denied", "Storage permission is required to select images.", "OK");
                        return;
                    }
                }

                var result = await FilePicker.PickAsync(new PickOptions
                {
                    PickerTitle = "Select Profile Picture",
                    FileTypes = FilePickerFileType.Images
                });

                if (result != null)
                {
                    await SaveProfileImageAsync(result);
                }
            }
            catch (PermissionException)
            {
                await DisplayAlert("Permission Denied", "Storage permission is required.", "OK");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ProfilePage ERROR] PickPhotoAsync: {ex.Message}");
                await DisplayAlert("Error", "Unable to select image.", "OK");
            }
        }

        private async Task SaveProfileImageAsync(FileResult photoFile)
        {
            // Delete old image if exists
            if (!string.IsNullOrWhiteSpace(_currentUser?.ProfileImagePath) && File.Exists(_currentUser.ProfileImagePath))
            {
                try { File.Delete(_currentUser.ProfileImagePath); } catch { }
            }

            // Save new image to local app directory
            var appDataDir = FileSystem.AppDataDirectory;
            var fileName = $"profile_{_currentUser!.Id}_{DateTime.Now:yyyyMMddHHmmss}{Path.GetExtension(photoFile.FileName)}";
            var destPath = Path.Combine(appDataDir, fileName);

            using (var sourceStream = await photoFile.OpenReadAsync())
            using (var destStream = File.Create(destPath))
            {
                await sourceStream.CopyToAsync(destStream);
            }

            // Update user and UI
            _currentUser.ProfileImagePath = destPath;
            await UserService.Instance.UpdateUserAsync(_currentUser);
            ProfileImage.Source = ImageSource.FromFile(destPath);
            DeleteImageBtn.IsVisible = true;
            MessageLabel.Text = "Profile picture updated.";
            await Task.Delay(2000);
            MessageLabel.Text = string.Empty;
        }

        private async void OnDeleteImageClicked(object? sender, EventArgs e)
        {
            try
            {
                var confirm = await DisplayAlert("Delete Photo", "Remove this profile picture?", "Delete", "Cancel");
                if (!confirm) return;

                if (!string.IsNullOrWhiteSpace(_currentUser?.ProfileImagePath) && File.Exists(_currentUser.ProfileImagePath))
                {
                    try { File.Delete(_currentUser.ProfileImagePath); } catch { }
                }

                _currentUser!.ProfileImagePath = string.Empty;
                await UserService.Instance.UpdateUserAsync(_currentUser);
                ProfileImage.Source = "profile_placeholder.png";
                DeleteImageBtn.IsVisible = false;
                MessageLabel.Text = "Profile picture removed.";
                await Task.Delay(2000);
                MessageLabel.Text = string.Empty;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ProfilePage ERROR] OnDeleteImageClicked: {ex.Message}");
                await DisplayAlert("Error", "Unable to delete photo.", "OK");
            }
        }
        
        private async void OnEmergencySettingsClicked(object sender, EventArgs e)
        {
            try
            {
                await DisplayAlert("Emergency Settings", "Emergency settings configuration coming soon!\n\nHere you'll be able to:\n• Configure alert preferences\n• Set notification radius\n• Manage emergency contacts\n• Enable/disable location sharing", "OK");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ProfilePage ERROR] OnEmergencySettingsClicked: {ex.Message}");
                await DisplayAlert("Error", "Unable to open emergency settings.", "OK");
            }
        }
    }
}
