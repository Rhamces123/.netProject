using MauiAppproject.Models;
using MauiAppproject.Services;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace MauiAppproject
{
    public partial class ReportDetailPage : ContentPage
    {
        private IncidentReport? _report;
        private ObservableCollection<MediaItem> _mediaItems = new ObservableCollection<MediaItem>();

        public ReportDetailPage()
        {
            InitializeComponent();
        }

        public ReportDetailPage(IncidentReport report) : this()
        {
            _report = report;
            BindingContext = report;
            LoadReportDetails();
            LoadMediaAttachments();
        }

        private void LoadReportDetails()
        {
            try
            {
                if (_report == null) return;

                Debug.WriteLine($"[ReportDetailPage] Loading details for: {_report.ReferenceNumber}");

                // Header elements
                HeaderReferenceLabel.Text = $"Reference: {_report.ReferenceNumber}";
                HeaderStatusLabel.Text = _report.Status;
                HeaderStatusLabel.TextColor = Color.Parse(_report.GetStatusColor());

                // Incident Type Card
                IncidentIconLabel.Text = _report.IconEmoji;
                IncidentTypeLabel.Text = _report.IncidentType;

                // Location Card
                LocationLabel.Text = _report.Location;

                // GPS Coordinates (if available)
                if (_report.Latitude.HasValue && _report.Longitude.HasValue)
                {
                    LatitudeLabel.Text = $"Lat: {_report.Latitude.Value:F6}";
                    LongitudeLabel.Text = $"Lng: {_report.Longitude.Value:F6}";
                    GPSGrid.IsVisible = true;
                }

                // Description Card (only show if description exists)
                if (!string.IsNullOrEmpty(_report.Description))
                {
                    DescriptionLabel.Text = _report.Description;
                    DescriptionFrame.IsVisible = true;
                }

                // Reporter Name
                if (!string.IsNullOrEmpty(_report.ReporterName))
                {
                    ReporterNameLabel.Text = _report.ReporterName;
                }
                else
                {
                    ReporterNameLabel.Text = "Anonymous";
                }

                // Severity
                SeverityLabel.Text = _report.Severity;
                SeverityLabel.BackgroundColor = Color.Parse(_report.GetSeverityColor());

                // Date and Reference
                DateLabel.Text = $"{_report.SubmittedAt:MMM dd, yyyy • HH:mm}";
                ReferenceNumberLabel.Text = _report.ReferenceNumber;

                Debug.WriteLine("[ReportDetailPage] Details loaded successfully");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportDetailPage ERROR] LoadReportDetails: {ex.Message}");
            }
        }

        private async void OnShareClicked(object? sender, EventArgs e)
        {
            try
            {
                if (_report == null) return;

                Debug.WriteLine("[ReportDetailPage] Sharing report details");

                var shareText = $"🚨 Emergency Report\n\n" +
                               $"Reference: {_report.ReferenceNumber}\n" +
                               $"Type: {_report.IncidentType}\n" +
                               $"Status: {_report.Status}\n" +
                               $"Severity: {_report.Severity}\n" +
                               $"Location: {_report.Location}\n" +
                               $"Date: {_report.SubmittedAt:MMM dd, yyyy HH:mm}\n";

                if (!string.IsNullOrEmpty(_report.Description))
                {
                    shareText += $"\nDescription: {_report.Description}";
                }

                if (!string.IsNullOrEmpty(_report.ReporterName))
                {
                    shareText += $"\nReporter: {_report.ReporterName}";
                }

                shareText += $"\n\nReported via Emergency App";

                await Share.Default.RequestAsync(new ShareTextRequest
                {
                    Text = shareText,
                    Title = "Emergency Report Details"
                });

                Debug.WriteLine("[ReportDetailPage] Share completed successfully");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportDetailPage ERROR] OnShareClicked: {ex.Message}");
                await DisplayAlert("Error", "Unable to share report details", "OK");
            }
        }

        private void LoadMediaAttachments()
        {
            try
            {
                if (_report == null || _report.MediaPaths == null || _report.MediaPaths.Count == 0)
                {
                    MediaFrame.IsVisible = false;
                    Debug.WriteLine("[ReportDetailPage] No media attachments found");
                    return;
                }

                Debug.WriteLine($"[ReportDetailPage] Loading {_report.MediaPaths.Count} media attachments");

                _mediaItems.Clear();
                foreach (var mediaPath in _report.MediaPaths)
                {
                    if (!string.IsNullOrEmpty(mediaPath))
                    {
                        var mediaItem = new MediaItem(mediaPath);
                        _mediaItems.Add(mediaItem);
                        Debug.WriteLine($"[ReportDetailPage] Added media: {mediaItem.FileName}");
                    }
                }

                if (_mediaItems.Count > 0)
                {
                    MediaCollectionView.ItemsSource = _mediaItems;
                    MediaFrame.IsVisible = true;
                    NoMediaLabel.IsVisible = false;
                    Debug.WriteLine($"[ReportDetailPage] Media section visible with {_mediaItems.Count} items");
                }
                else
                {
                    MediaFrame.IsVisible = false;
                    Debug.WriteLine("[ReportDetailPage] No valid media items to display");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportDetailPage ERROR] LoadMediaAttachments: {ex.Message}");
                MediaFrame.IsVisible = false;
            }
        }

        private async void OnMediaTapped(object? sender, TappedEventArgs e)
        {
            try
            {
                if (sender is Frame frame && frame.BindingContext is MediaItem mediaItem)
                {
                    Debug.WriteLine($"[ReportDetailPage] Media tapped: {mediaItem.FileName}");

                    if (mediaItem.IsImage)
                    {
                        // Show image in full screen
                        await ShowImageFullscreen(mediaItem.FilePath);
                    }
                    else if (mediaItem.IsVideo)
                    {
                        // Show video player
                        await ShowVideoPlayer(mediaItem.FilePath);
                    }
                    else
                    {
                        // Show file info
                        await DisplayAlert("File Info", 
                            $"File: {mediaItem.FileName}\nSize: {mediaItem.FileSize}\nPath: {mediaItem.FilePath}", 
                            "OK");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportDetailPage ERROR] OnMediaTapped: {ex.Message}");
                await DisplayAlert("Error", "Unable to open media file", "OK");
            }
        }

        private async Task ShowImageFullscreen(string imagePath)
        {
            try
            {
                Debug.WriteLine($"[ReportDetailPage] Showing image: {imagePath}");
                
                // Create a simple image display page
                var imagePage = new ContentPage();
                imagePage.Title = "Image Viewer";
                
                var scroll = new ScrollView();
                var image = new Image 
                { 
                    Source = ImageSource.FromFile(imagePath),
                    Aspect = Aspect.AspectFit,
                    MinimumHeightRequest = 300,
                    MinimumWidthRequest = 300
                };
                
                scroll.Content = image;
                imagePage.Content = scroll;
                
                await Navigation.PushAsync(imagePage);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportDetailPage ERROR] ShowImageFullscreen: {ex.Message}");
                await DisplayAlert("Error", "Unable to display image", "OK");
            }
        }

        private async Task ShowVideoPlayer(string videoPath)
        {
            try
            {
                Debug.WriteLine($"[ReportDetailPage] Showing video: {videoPath}");
                
                // Create a simple video player page
                var videoPage = new ContentPage();
                videoPage.Title = "Video Player";
                
                var layout = new StackLayout
                {
                    Padding = 20,
                    VerticalOptions = LayoutOptions.Center
                };
                
                var label = new Label
                {
                    Text = $"🎥 {System.IO.Path.GetFileName(videoPath)}",
                    FontSize = 18,
                    FontAttributes = FontAttributes.Bold,
                    HorizontalOptions = LayoutOptions.Center
                };
                
                var playButton = new Button
                {
                    Text = "▶️ Play Video",
                    BackgroundColor = Color.Parse("#FF6B6B"),
                    TextColor = Colors.White,
                    CornerRadius = 25,
                    WidthRequest = 200,
                    HeightRequest = 50
                };
                
                playButton.Clicked += async (s, e) => {
                    await DisplayAlert("Video Player", "Video playback would be implemented here with MediaElement or a custom video player.\n\nFile: " + System.IO.Path.GetFileName(videoPath), "OK");
                };
                
                layout.Children.Add(label);
                layout.Children.Add(playButton);
                
                videoPage.Content = layout;
                
                await Navigation.PushAsync(videoPage);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportDetailPage ERROR] ShowVideoPlayer: {ex.Message}");
                await DisplayAlert("Error", "Unable to play video", "OK");
            }
        }

        private async void OnBackClicked(object? sender, EventArgs e)
        {
            try
            {
                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportDetailPage ERROR] OnBackClicked: {ex.Message}");
            }
        }

        private async void OnUpdateStatusClicked(object? sender, EventArgs e)
        {
            try
            {
                if (_report == null) return;

                string result = await DisplayActionSheet(
                    "Update Status",
                    "Cancel",
                    null,
                    "Submitted",
                    "Acknowledged",
                    "In Progress",
                    "Resolved");

                if (!string.IsNullOrEmpty(result) && result != "Cancel")
                {
                    _report.Status = result;
                    _report.SetUpdated();

                    // Update in database
                    var success = await ReportServicePro.Instance.UpdateReportAsync(_report);
                    
                    if (success)
                    {
                        // Update header status
                        HeaderStatusLabel.Text = _report.Status;
                        HeaderStatusLabel.TextColor = Color.Parse(_report.GetStatusColor());
                        
                        await DisplayAlert("Success", "Status updated successfully", "OK");
                        Debug.WriteLine($"[ReportDetailPage] Status updated to: {result}");
                    }
                    else
                    {
                        await DisplayAlert("Error", "Failed to update status", "OK");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportDetailPage ERROR] OnUpdateStatusClicked: {ex.Message}");
                await DisplayAlert("Error", "Failed to update status", "OK");
            }
        }

        private async void OnDeleteClicked(object? sender, EventArgs e)
        {
            try
            {
                if (_report == null) return;

                bool confirm = await DisplayAlert(
                    "Confirm Delete",
                    $"Are you sure you want to delete report {_report.ReferenceNumber}?",
                    "Delete",
                    "Cancel");

                if (confirm)
                {
                    var success = await ReportServicePro.Instance.DeleteReportAsync(_report.Id);
                    
                    if (success)
                    {
                        await DisplayAlert("Success", "Report deleted successfully", "OK");
                        await Navigation.PopAsync();
                        Debug.WriteLine($"[ReportDetailPage] Report deleted: {_report.ReferenceNumber}");
                    }
                    else
                    {
                        await DisplayAlert("Error", "Failed to delete report", "OK");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportDetailPage ERROR] OnDeleteClicked: {ex.Message}");
                await DisplayAlert("Error", "Failed to delete report", "OK");
            }
        }
    }
}
