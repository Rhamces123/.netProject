using MauiAppproject.Models;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.ApplicationModel.Communication;
using System.Diagnostics;

namespace MauiAppproject
{
    public partial class EmergencyHotlinePage : ContentPage
    {
        private readonly List<HotlineContact> _hotlines = new();

        public EmergencyHotlinePage()
        {
            InitializeComponent();
            LoadHotlines();
        }

        private void LoadHotlines()
        {
            _hotlines.Clear();
            _hotlines.AddRange(new List<HotlineContact>
            {
                new HotlineContact { Name = "Police", Number = "911", Description = "Report crimes, emergencies, and safety threats", IconEmoji = "👮" },
                new HotlineContact { Name = "Fire Department", Number = "911", Description = "Fire incidents and rescue operations", IconEmoji = "🚒" },
                new HotlineContact { Name = "Ambulance / Medical", Number = "911", Description = "Medical emergencies and ambulance request", IconEmoji = "🚑" },
                new HotlineContact { Name = "Disaster Response", Number = "911", Description = "Storm, flood, earthquake assistance", IconEmoji = "⛈️" },
            });

            HotlinesCollectionView.ItemsSource = _hotlines;
        }

        private async void OnBackClicked(object? sender, EventArgs e)
        {
            try
            {
                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[EmergencyHotlinePage ERROR] Back: {ex.Message}");
            }
        }

        private async void OnHotlineTapped(object? sender, TappedEventArgs e)
        {
            if (e.Parameter is HotlineContact hotline)
            {
                await TryCallAsync(hotline.Number, hotline.Name);
            }
        }

        private async void OnCallClicked(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is HotlineContact hotline)
            {
                await TryCallAsync(hotline.Number, hotline.Name);
            }
        }

        private async void OnCopyClicked(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is HotlineContact hotline)
            {
                try
                {
                    await Clipboard.Default.SetTextAsync(hotline.Number);
                    await DisplayAlert("Copied", $"{hotline.Name} number copied", "OK");
                }
                catch
                {
                    await DisplayAlert("Error", "Unable to copy number", "OK");
                }
            }
        }

        private async void OnCall911Clicked(object? sender, EventArgs e)
        {
            await TryCallAsync("911", "Emergency");
        }

        private async Task TryCallAsync(string number, string title)
        {
            try
            {
                var confirm = await DisplayAlert(title, $"Call {number}?", "Call", "Cancel");
                if (!confirm) return;

                if (PhoneDialer.Default.IsSupported)
                {
                    PhoneDialer.Default.Open(number);
                }
                else
                {
                    await DisplayAlert("Not Supported", "Phone dialer is not supported on this device", "OK");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[EmergencyHotlinePage ERROR] Dial: {ex.Message}");
                await DisplayAlert("Error", "Unable to make call", "OK");
            }
        }

        private async void OnSafetyTipsClicked(object? sender, EventArgs e)
        {
            await DisplayAlert(
                "Safety Tips",
                "- Stay calm and describe the emergency clearly\n- Share your exact location\n- Follow instructions from responders\n- Keep your phone line open if asked",
                "OK");
        }
    }
}
