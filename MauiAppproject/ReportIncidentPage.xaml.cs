using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Media;
using System.Collections.ObjectModel;
using MauiAppproject.Models;
using MauiAppproject.Services;

namespace MauiAppproject
{
    public partial class ReportIncidentPage : ContentPage
    {
        private ObservableCollection<string> attachedMedia = new ObservableCollection<string>();
        private string selectedSeverity = "Medium";

        public ReportIncidentPage()
        {
            InitializeComponent();
            
            // Initialize incident types
            var incidentTypes = new List<string>
            {
                "Fire",
                "Medical Emergency",
                "Traffic Accident",
                "Crime",
                "Natural Disaster",
                "Public Safety",
                "Other"
            };
            IncidentTypePicker.ItemsSource = incidentTypes;
        }

        private async void OnSeverityClicked(object? sender, EventArgs e)
        {
            try
            {
                if (sender is Button button)
                {
                    // Reset all buttons to default state
                    LowButton.BackgroundColor = Color.Parse("#E0E0E0");
                    MediumButton.BackgroundColor = Color.Parse("#E0E0E0");
                    HighButton.BackgroundColor = Color.Parse("#E0E0E0");

                    // Highlight selected button
                    switch (button.Text)
                    {
                        case "Low":
                            LowButton.BackgroundColor = Color.Parse("#4CAF50");
                            selectedSeverity = "Low";
                            break;
                        case "Medium":
                            MediumButton.BackgroundColor = Color.Parse("#FF9800");
                            selectedSeverity = "Medium";
                            break;
                        case "High":
                            HighButton.BackgroundColor = Color.Parse("#F44336");
                            selectedSeverity = "High";
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Error selecting severity: {ex.Message}", "OK");
            }
        }

        private async void OnBackClicked(object? sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnUseCurrentLocation(object? sender, EventArgs e)
        {
            try
            {
                var location = await Geolocation.Default.GetLastKnownLocationAsync();
                if (location != null)
                {
                    LocationEditor.Text = $"Lat: {location.Latitude:F6}, Lng: {location.Longitude:F6}";
                }
                else
                {
                    await DisplayAlert("Location", "Unable to get current location", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Location error: {ex.Message}", "OK");
            }
        }

        private async void OnTakePhoto(object? sender, EventArgs e)
        {
            try
            {
                if (MediaPicker.Default.IsCaptureSupported)
                {
                    FileResult photo = await MediaPicker.Default.CapturePhotoAsync();
                    if (photo != null)
                    {
                        attachedMedia.Add(photo.FullPath);
                        UpdateMediaPreview();
                    }
                }
                else
                {
                    await DisplayAlert("Camera", "Camera not available", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Camera error: {ex.Message}", "OK");
            }
        }

        private async void OnTakeVideo(object? sender, EventArgs e)
        {
            try
            {
                if (MediaPicker.Default.IsCaptureSupported)
                {
                    FileResult video = await MediaPicker.Default.CaptureVideoAsync();
                    if (video != null)
                    {
                        attachedMedia.Add(video.FullPath);
                        UpdateMediaPreview();
                    }
                }
                else
                {
                    await DisplayAlert("Camera", "Video recording not available", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Video error: {ex.Message}", "OK");
            }
        }

        private void UpdateMediaPreview()
        {
            if (attachedMedia.Count > 0)
            {
                MediaPreviewFrame.IsVisible = true;
                NoMediaLabel.IsVisible = false;
                MediaContainer.ItemsSource = attachedMedia;
            }
            else
            {
                MediaPreviewFrame.IsVisible = false;
                NoMediaLabel.IsVisible = true;
            }
        }

        private async void OnSubmitClicked(object? sender, EventArgs e)
        {
            try
            {
                // Validate required fields
                if (IncidentTypePicker.SelectedItem == null)
                {
                    await DisplayAlert("Validation", "Please select an incident type", "OK");
                    return;
                }

                if (string.IsNullOrWhiteSpace(LocationEditor.Text))
                {
                    await DisplayAlert("Validation", "Please enter a location", "OK");
                    return;
                }

                // Show confirmation
                bool confirm = await DisplayAlert(
                    "Confirm Submission", 
                    $"Are you sure you want to submit this incident report?", 
                    "Yes", 
                    "No");

                if (confirm)
                {
                    // Create report with enhanced fields
                    var report = new IncidentReport
                    {
                        IncidentType = IncidentTypePicker.SelectedItem?.ToString() ?? "",
                        Location = LocationEditor.Text,
                        SubmittedAt = DateTime.Now,
                        Status = "Submitted",
                        MediaCount = attachedMedia.Count,
                        MediaPaths = attachedMedia.ToList(), // Store media file paths
                        IconEmoji = GetIconForIncidentType(IncidentTypePicker.SelectedItem?.ToString() ?? ""),
                        Description = DescriptionEditor.Text ?? "",
                        ReporterName = NameEntry.Text ?? "",
                        Severity = selectedSeverity,
                        Latitude = GetLocationLatitude(LocationEditor.Text),
                        Longitude = GetLocationLongitude(LocationEditor.Text)
                    };

                    // Save report using production service
                    var success = await ReportServicePro.Instance.AddReportAsync(report);

                    if (success)
                    {
                        // Show success with reference number
                        await DisplayAlert(
                            "Success", 
                            $"Incident report submitted successfully!\n\nReference: {report.ReferenceNumber}\n\nEmergency services have been notified.", 
                            "OK");

                        // Clear form
                        IncidentTypePicker.SelectedItem = null;
                        LocationEditor.Text = string.Empty;
                        DescriptionEditor.Text = string.Empty;
                        NameEntry.Text = string.Empty;
                        attachedMedia.Clear();
                        UpdateMediaPreview();
                        
                        // Reset severity to default
                        selectedSeverity = "Medium";
                        LowButton.BackgroundColor = Color.Parse("#E0E0E0");
                        MediumButton.BackgroundColor = Color.Parse("#FF9800");
                        HighButton.BackgroundColor = Color.Parse("#E0E0E0");

                        // Navigate back to main page
                        await Navigation.PopAsync();
                    }
                    else
                    {
                        await DisplayAlert("Error", "Failed to save report to database", "OK");
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Submission failed: {ex.Message}", "OK");
            }
        }

        private string GetIconForIncidentType(string incidentType)
        {
            return incidentType switch
            {
                "Fire" => "🔥",
                "Medical Emergency" => "🚑",
                "Traffic Accident" => "🚗",
                "Crime" => "🚨",
                "Natural Disaster" => "⛈️",
                "Public Safety" => "👮",
                "Other" => "📋",
                _ => "📋"
            };
        }

        private double? GetLocationLatitude(string locationText)
        {
            try
            {
                if (locationText.Contains("Lat:") && locationText.Contains("Lng:"))
                {
                    var parts = locationText.Split(',');
                    var latPart = parts.FirstOrDefault(p => p.Contains("Lat:"));
                    if (latPart != null)
                    {
                        var latValue = latPart.Replace("Lat:", "").Trim();
                        if (double.TryParse(latValue, out double lat))
                            return lat;
                    }
                }
            }
            catch { }
            return null;
        }

        private double? GetLocationLongitude(string locationText)
        {
            try
            {
                if (locationText.Contains("Lat:") && locationText.Contains("Lng:"))
                {
                    var parts = locationText.Split(',');
                    var lngPart = parts.FirstOrDefault(p => p.Contains("Lng:"));
                    if (lngPart != null)
                    {
                        var lngValue = lngPart.Replace("Lng:", "").Trim();
                        if (double.TryParse(lngValue, out double lng))
                            return lng;
                    }
                }
            }
            catch { }
            return null;
        }
    }
}
