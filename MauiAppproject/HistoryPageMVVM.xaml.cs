using MauiAppproject.Models;
using MauiAppproject.ViewModels;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace MauiAppproject
{
    public partial class HistoryPageMVVM : ContentPage
    {
        private ReportViewModel _viewModel;
        private ObservableCollection<MediaItem> _mediaItems = new();
        private string? _currentMediaPath;

        public HistoryPageMVVM()
        {
            try
            {
                InitializeComponent();
                _viewModel = (ReportViewModel)BindingContext;
                
                // Add back command since it's not in the ViewModel
                _viewModel.BackCommand = new Command(async () => await Navigation.PopAsync());
                
                Debug.WriteLine("[HistoryPageMVVM] Page initialized");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[HistoryPageMVVM ERROR] Constructor: {ex.Message}");
            }
        }

        protected override async void OnAppearing()
        {
            try
            {
                base.OnAppearing();
                Debug.WriteLine("[HistoryPageMVVM] OnAppearing - Loading reports");

                // Load reports when page appears
                await _viewModel.LoadReportsAsync();
                
                Debug.WriteLine("[HistoryPageMVVM] OnAppearing - Complete");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[HistoryPageMVVM ERROR] OnAppearing: {ex.Message}");
                await DisplayAlert("Error", $"Failed to load reports: {ex.Message}", "OK");
            }
        }

        protected override void OnDisappearing()
        {
            try
            {
                base.OnDisappearing();
                _viewModel?.Cleanup();
                Debug.WriteLine("[HistoryPageMVVM] OnDisappearing - Cleanup complete");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[HistoryPageMVVM ERROR] OnDisappearing: {ex.Message}");
            }
        }

        private async void OnReportTapped(IncidentReport report)
        {
            try
            {
                if (report != null)
                {
                    Debug.WriteLine($"[HistoryPageMVVM] Report tapped: {report.ReferenceNumber}");
                    
                    // Populate dialog data
                    DialogReferenceNumber.Text = report.ReferenceNumber;
                    DialogStatusLabel.Text = report.Status;
                    DialogSeverityLabel.Text = report.Severity;
                    DialogTypeLabel.Text = report.IncidentType;
                    DialogLocationLabel.Text = report.Location;
                    DialogDescriptionLabel.Text = string.IsNullOrEmpty(report.Description) 
                        ? "No description provided" 
                        : report.Description;
                    DialogMediaLabel.Text = $"{report.MediaCount} media file(s) attached - Tap to view";
                    DialogMediaFrame.IsVisible = report.MediaCount > 0;
                    DialogDateLabel.Text = $"Submitted on {report.SubmittedAt:MMM dd, yyyy • HH:mm}";
                    
                    // Store first media path for viewing
                    var mediaPaths = report.MediaPaths;
                    _currentMediaPath = mediaPaths.FirstOrDefault(p => File.Exists(p));
                    
                    // Show dialog
                    DialogOverlay.IsVisible = true;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[HistoryPageMVVM ERROR] OnReportTapped: {ex.Message}");
                await DisplayAlert("Error", "Failed to show report details", "OK");
            }
        }

        private async void OnMediaLabelTapped(object? sender, TappedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_currentMediaPath) || !File.Exists(_currentMediaPath))
                {
                    await DisplayAlert("Error", "Media file not found", "OK");
                    return;
                }

                Debug.WriteLine($"[HistoryPageMVVM] Media label tapped: {_currentMediaPath}");
                var isVideo = IsVideoFile(_currentMediaPath);

                // Update dialog title
                MediaDialogTitle.Text = isVideo ? "Video" : "Image";

                if (isVideo)
                {
                    // Show video placeholder
                    ImageScrollView.IsVisible = false;
                    VideoPlaceholderGrid.IsVisible = true;
                }
                else
                {
                    // Load and show image
                    VideoPlaceholderGrid.IsVisible = false;
                    DialogMediaImage.Source = ImageSource.FromFile(_currentMediaPath);
                    ImageScrollView.IsVisible = true;
                }

                // Show media dialog overlay
                MediaDialogOverlay.IsVisible = true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[HistoryPageMVVM ERROR] OnMediaLabelTapped: {ex.Message}");
                await DisplayAlert("Error", "Failed to load media", "OK");
            }
        }

        private async void OnPlayVideoClicked(object? sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(_currentMediaPath) && File.Exists(_currentMediaPath))
                {
                    await Launcher.Default.OpenAsync(new OpenFileRequest("View Video", new ReadOnlyFile(_currentMediaPath)));
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[HistoryPageMVVM ERROR] OnPlayVideoClicked: {ex.Message}");
                await DisplayAlert("Error", "Failed to play video", "OK");
            }
        }

        private void OnCloseMediaDialogClicked(object? sender, EventArgs e)
        {
            MediaDialogOverlay.IsVisible = false;
            DialogMediaImage.Source = null; // Clear image memory
        }

        private bool IsVideoFile(string path)
        {
            var videoExtensions = new[] { ".mp4", ".mov", ".avi", ".mkv", ".wmv", ".flv", ".webm" };
            var ext = Path.GetExtension(path).ToLowerInvariant();
            return videoExtensions.Contains(ext);
        }

        private async void OnMediaTapped(object? sender, TappedEventArgs e)
        {
            try
            {
                if (e.Parameter is string mediaPath && File.Exists(mediaPath))
                {
                    Debug.WriteLine($"[HistoryPageMVVM] Media tapped: {mediaPath}");
                    
                    if (IsVideoFile(mediaPath))
                    {
                        // For videos, open with system video player
                        await Launcher.Default.OpenAsync(new OpenFileRequest("View Video", new ReadOnlyFile(mediaPath)));
                    }
                    else
                    {
                        // For images, show in overlay dialog
                        _currentMediaPath = mediaPath;
                        MediaDialogTitle.Text = "Image";
                        VideoPlaceholderGrid.IsVisible = false;
                        DialogMediaImage.Source = ImageSource.FromFile(mediaPath);
                        ImageScrollView.IsVisible = true;
                        MediaDialogOverlay.IsVisible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[HistoryPageMVVM ERROR] OnMediaTapped: {ex.Message}");
                await DisplayAlert("Error", "Failed to open media file", "OK");
            }
        }

        private void OnCloseDialogClicked(object? sender, EventArgs e)
        {
            DialogOverlay.IsVisible = false;
            _currentMediaPath = null;
        }

        public Command ReportTappedCommand => new Command<IncidentReport>(OnReportTapped);
    }
}
