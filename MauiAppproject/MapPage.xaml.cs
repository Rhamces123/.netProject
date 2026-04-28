using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Diagnostics;
using MauiAppproject.Services;

namespace MauiAppproject
{
    public partial class MapPage : ContentPage
    {
        private double _currentLat = 10.22;
        private double _currentLng = 123.75;
        private double? _selectedLat = null;
        private double? _selectedLng = null;
        private string? _selectedPlaceName = null;

        private readonly List<PlaceInfo> _allPlaces = new()
        {
            new PlaceInfo("Barangay Panicuason", 10.225, 123.755, "barangay"),
            new PlaceInfo("Barangay Bagumbayan", 10.218, 123.748, "barangay"),
            new PlaceInfo("Barangay Concepcion", 10.232, 123.762, "barangay"),
            new PlaceInfo("Barangay Del Rosario", 10.215, 123.745, "barangay"),
            new PlaceInfo("Barangay San Felipe", 10.228, 123.758, "barangay"),
            new PlaceInfo("Bicol Medical Center", 10.220, 123.750, "hospital"),
            new PlaceInfo("Naga City Hospital", 10.215, 123.755, "hospital"),
            new PlaceInfo("Naga City Police Station", 10.222, 123.752, "police"),
            new PlaceInfo("Bureau of Fire Protection", 10.224, 123.754, "fire"),
            new PlaceInfo("Naga City Hall", 10.221, 123.751, "government"),
            new PlaceInfo("SM City Naga", 10.226, 123.756, "mall"),
            new PlaceInfo("LCC Mall Naga", 10.219, 123.749, "mall"),
            new PlaceInfo("Ateneo de Naga", 10.223, 123.753, "school"),
            new PlaceInfo("University of Nueva Caceres", 10.227, 123.757, "school"),
            new PlaceInfo("Basilica Penafrancia", 10.216, 123.754, "church"),
            new PlaceInfo("Naga Cathedral", 10.224, 123.751, "church"),
            new PlaceInfo("Puregold Naga", 10.230, 123.760, "grocery"),
            new PlaceInfo("Robinsons Place Naga", 10.225, 123.765, "mall"),
            new PlaceInfo("Jollibee Panganiban", 10.218, 123.750, "food"),
            new PlaceInfo("McDonald's Magsaysay", 10.226, 123.755, "food"),
        };

        private List<PlaceInfo> _nearbyPlaces = new();

        public MapPage()
        {
            InitializeComponent();
            LoadCurrentLocation();
        }

        private async void LoadCurrentLocation()
        {
            try
            {
                var location = await Geolocation.Default.GetLastKnownLocationAsync();
                if (location == null)
                {
                    var request = new GeolocationRequest(GeolocationAccuracy.Medium);
                    location = await Geolocation.Default.GetLocationAsync(request);
                }

                if (location != null)
                {
                    _currentLat = location.Latitude;
                    _currentLng = location.Longitude;
                    LocationLabel.Text = $"Lat: {_currentLat:F4}, Lng: {_currentLng:F4}";
                    
                    // Register user location with AlertService for nearby notifications
                    AlertService.Instance.UpdateUserLocation(
                        "current_user", // In real app, this would be actual user ID
                        "Current User",
                        _currentLat,
                        _currentLng
                    );
                }
                else
                {
                    LocationLabel.Text = "Using default location";
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[MapPage] Location error: {ex.Message}");
                LocationLabel.Text = "Location unavailable";
            }
            finally
            {
                GenerateNearbyPlaces();
                PopulateNearbyPlacesButtons();
                LoadInteractiveMap(_currentLat, _currentLng);
            }
        }

        private void GenerateNearbyPlaces()
        {
            const double maxDistanceKm = 5.0;
            
            _nearbyPlaces = _allPlaces
                .Select(p => new { Place = p, Distance = CalculateDistance(_currentLat, _currentLng, p.Lat, p.Lng) })
                .Where(x => x.Distance <= maxDistanceKm)
                .OrderBy(x => x.Distance)
                .Take(6)
                .Select(x => x.Place)
                .ToList();

            Debug.WriteLine($"[MapPage] Found {_nearbyPlaces.Count} nearby places");
        }

        private void PopulateNearbyPlacesButtons()
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                if (NearbyPlacesContainer == null) return;

                // Clear existing buttons except Current Location
                for (int i = NearbyPlacesContainer.Children.Count - 1; i >= 0; i--)
                {
                    if (NearbyPlacesContainer.Children[i] is Button btn && btn.Text != "Current Location")
                    {
                        NearbyPlacesContainer.Children.RemoveAt(i);
                    }
                }

                // Add nearby place buttons
                foreach (var place in _nearbyPlaces)
                {
                    var color = place.Type switch
                    {
                        "hospital" => "#f44336",
                        "police" => "#2196F3",
                        "fire" => "#FF9800",
                        "mall" => "#E91E63",
                        "school" => "#00BCD4",
                        "church" => "#FFEB3B",
                        "food" => "#FF5722",
                        _ => "#4CAF50" // barangay and others
                    };

                    var button = new Button
                    {
                        Text = place.Name,
                        BackgroundColor = Color.FromArgb(color),
                        TextColor = Colors.White,
                        CornerRadius = 20,
                        Padding = new Thickness(12, 6),
                        FontSize = 12,
                        CommandParameter = place.Name
                    };
                    
                    button.Clicked += (s, e) => 
                    {
                        if (s is Button b)
                        {
                            var placeName = b.CommandParameter?.ToString();
                            var selectedPlace = _nearbyPlaces.FirstOrDefault(p => p.Name == placeName);
                            if (selectedPlace != null)
                            {
                                ShowLocationInfo(selectedPlace.Name, selectedPlace.Lat, selectedPlace.Lng);
                                CenterMapOnLocation(selectedPlace.Lat, selectedPlace.Lng);
                            }
                        }
                    };

                    NearbyPlacesContainer.Children.Add(button);
                }

                // Update label
                if (NearbyPlacesLabel != null)
                {
                    NearbyPlacesLabel.Text = _nearbyPlaces.Count > 0 
                        ? $"Nearby Places ({_nearbyPlaces.Count} found)" 
                        : "Nearby Places (none found - showing default)";
                }
            });
        }

        private double CalculateDistance(double lat1, double lng1, double lat2, double lng2)
        {
            const double R = 6371;
            var dLat = (lat2 - lat1) * Math.PI / 180;
            var dLng = (lng2 - lng1) * Math.PI / 180;
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                    Math.Sin(dLng / 2) * Math.Sin(dLng / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        private void LoadInteractiveMap(double lat, double lng)
        {
            var placesJson = GetNearbyPlacesJson();
            var latStr = lat.ToString(System.Globalization.CultureInfo.InvariantCulture);
            var lngStr = lng.ToString(System.Globalization.CultureInfo.InvariantCulture);
            
            var html = new System.Text.StringBuilder();
            html.AppendLine("<!DOCTYPE html>");
            html.AppendLine("<html>");
            html.AppendLine("<head>");
            html.AppendLine("    <meta charset='utf-8'>");
            html.AppendLine("    <meta name='viewport' content='width=device-width, initial-scale=1.0'>");
            html.AppendLine("    <link rel='stylesheet' href='https://unpkg.com/leaflet@1.9.4/dist/leaflet.css' />");
            html.AppendLine("    <script src='https://unpkg.com/leaflet@1.9.4/dist/leaflet.js'></script>");
            html.AppendLine("    <style>");
            html.AppendLine("        html, body { height: 100%; margin: 0; padding: 0; background: #f0f0f0; }");
            html.AppendLine("        #map { height: 100%; width: 100%; }");
            html.AppendLine("        .popup-content { text-align: center; font-family: system-ui; min-width: 120px; }");
            html.AppendLine("        .popup-content h3 { margin: 0 0 5px 0; font-size: 14px; color: #333; }");
            html.AppendLine("        .popup-content p { margin: 0 0 8px 0; font-size: 11px; color: #666; text-transform: capitalize; }");
            html.AppendLine("        .popup-content button { background: #4CAF50; color: white; border: none; padding: 5px 10px; border-radius: 4px; font-size: 11px; cursor: pointer; }");
            html.AppendLine("    </style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");
            html.AppendLine("    <div id='map'></div>");
            html.AppendLine("    <script>");
            html.AppendLine($"        var currentLat = {latStr};");
            html.AppendLine($"        var currentLng = {lngStr};");
            html.AppendLine($"        var places = {placesJson};");
            html.AppendLine("");
            html.AppendLine("        var map = L.map('map', { zoomControl: true }).setView([currentLat, currentLng], 15);");
            html.AppendLine("");
            html.AppendLine("        L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {");
            html.AppendLine("            maxZoom: 19,");
            html.AppendLine("            attribution: ''");
            html.AppendLine("        }).addTo(map);");
            html.AppendLine("");
            html.AppendLine("        // Current location");
            html.AppendLine("        var currentIcon = L.divIcon({");
            html.AppendLine("            className: 'current-location-marker',");
            html.AppendLine("            html: '<div style=\"background: #2196F3; width: 16px; height: 16px; border-radius: 50%; border: 3px solid white; box-shadow: 0 2px 4px rgba(0,0,0,0.3);\"></div>',");
            html.AppendLine("            iconSize: [22, 22],");
            html.AppendLine("            iconAnchor: [11, 11]");
            html.AppendLine("        });");
            html.AppendLine("        ");
            html.AppendLine("        L.marker([currentLat, currentLng], { icon: currentIcon }).addTo(map)");
            html.AppendLine("            .bindPopup('<div class=\"popup-content\"><h3>You are here</h3></div>').openPopup();");
            html.AppendLine("");
            html.AppendLine("        // Add place markers");
            html.AppendLine("        var colors = {");
            html.AppendLine("            'barangay': '#4CAF50',");
            html.AppendLine("            'hospital': '#f44336',");
            html.AppendLine("            'police': '#2196F3',");
            html.AppendLine("            'fire': '#FF9800',");
            html.AppendLine("            'government': '#9C27B0',");
            html.AppendLine("            'mall': '#E91E63',");
            html.AppendLine("            'school': '#00BCD4',");
            html.AppendLine("            'church': '#FFEB3B',");
            html.AppendLine("            'grocery': '#8BC34A',");
            html.AppendLine("            'food': '#FF5722'");
            html.AppendLine("        };");
            html.AppendLine("");
            html.AppendLine("        places.forEach(function(place, index) {");
            html.AppendLine("            var color = colors[place.type] || '#757575';");
            html.AppendLine("            var icon = L.divIcon({");
            html.AppendLine("                className: 'place-marker',");
            html.AppendLine("                html: '<div style=\"background: ' + color + '; width: 12px; height: 12px; border-radius: 50%; border: 2px solid white; box-shadow: 0 1px 3px rgba(0,0,0,0.3);\"></div>',");
            html.AppendLine("                iconSize: [16, 16],");
            html.AppendLine("                iconAnchor: [8, 8]");
            html.AppendLine("            });");
            html.AppendLine("            ");
            html.AppendLine("            var marker = L.marker([place.lat, place.lng], { icon: icon }).addTo(map);");
            html.AppendLine("            ");
            html.AppendLine("            marker.bindPopup('<div class=\"popup-content\"><h3>' + place.name + '</h3><p>' + place.type + '</p><button onclick=\"selectPlace(' + index + ')\">Select</button></div>');");
            html.AppendLine("            ");
            html.AppendLine("            marker.on('click', function() {");
            html.AppendLine("                selectPlace(index);");
            html.AppendLine("            });");
            html.AppendLine("        });");
            html.AppendLine("");
            html.AppendLine("        // Map click for custom location");
            html.AppendLine("        map.on('click', function(e) {");
            html.AppendLine("            var tempIcon = L.divIcon({");
            html.AppendLine("                className: 'custom-marker',");
            html.AppendLine("                html: '<div style=\"background: #FFC107; width: 14px; height: 14px; border-radius: 50%; border: 2px solid white; box-shadow: 0 1px 3px rgba(0,0,0,0.3);\"></div>',");
            html.AppendLine("                iconSize: [18, 18],");
            html.AppendLine("                iconAnchor: [9, 9]");
            html.AppendLine("            });");
            html.AppendLine("            ");
            html.AppendLine("            var marker = L.marker([e.latlng.lat, e.latlng.lng], { icon: tempIcon }).addTo(map);");
            html.AppendLine("            marker.bindPopup('<div class=\"popup-content\"><h3>Custom Location</h3><p>Lat: ' + e.latlng.lat.toFixed(5) + '<br>Lng: ' + e.latlng.lng.toFixed(5) + '</p><button onclick=\"selectCustom(' + e.latlng.lat + ',' + e.latlng.lng + ')\">Select</button></div>').openPopup();");
            html.AppendLine("        });");
            html.AppendLine("");
            html.AppendLine("        function selectPlace(index) {");
            html.AppendLine("            var p = places[index];");
            html.AppendLine("            window.location = 'maui://selectplace?name=' + encodeURIComponent(p.name) + '&lat=' + p.lat + '&lng=' + p.lng;");
            html.AppendLine("        }");
            html.AppendLine("");
            html.AppendLine("        function selectCustom(lat, lng) {");
            html.AppendLine("            window.location = 'maui://selectplace?name=Custom%20Location&lat=' + lat + '&lng=' + lng;");
            html.AppendLine("        }");
            html.AppendLine("    </script>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");

            MapWebView.Source = new HtmlWebViewSource { Html = html.ToString() };
            MapWebView.Navigated += OnMapNavigated;
            
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                await Task.Delay(1000);
                MapLoadingIndicator.IsVisible = false;
                MapLoadingIndicator.IsRunning = false;
            });
        }

        private string GetNearbyPlacesJson()
        {
            var entries = _nearbyPlaces.Select(p => 
                $"{{ \"name\": \"{p.Name}\", \"lat\": {p.Lat.ToString(System.Globalization.CultureInfo.InvariantCulture)}, \"lng\": {p.Lng.ToString(System.Globalization.CultureInfo.InvariantCulture)}, \"type\": \"{p.Type}\" }}"
            );
            return "[" + string.Join(", ", entries) + "]";
        }

        private void OnMapNavigated(object? sender, WebNavigatedEventArgs e)
        {
            Debug.WriteLine($"[MapPage] Navigated: {e.Url}");
            
            if (e.Url?.StartsWith("maui://selectplace") == true)
            {
                var uri = new Uri(e.Url);
                var query = System.Web.HttpUtility.ParseQueryString(uri.Query);
                
                var name = query["name"] ?? "Unknown";
                var lat = double.TryParse(query["lat"], out var l) ? l : _currentLat;
                var lng = double.TryParse(query["lng"], out var ln) ? ln : _currentLng;
                
                MainThread.BeginInvokeOnMainThread(() => ShowLocationInfo(name, lat, lng));
            }
        }

        private void OnCurrentLocationClicked(object? sender, EventArgs e)
        {
            ShowLocationInfo("Your Current Location", _currentLat, _currentLng);
            LoadInteractiveMap(_currentLat, _currentLng);
        }

        private void OnBarangayClicked(object? sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is string placeName)
            {
                var place = _nearbyPlaces.FirstOrDefault(p => p.Name == placeName) ?? 
                           _allPlaces.FirstOrDefault(p => p.Name == placeName);
                           
                if (place != null)
                {
                    ShowLocationInfo(place.Name, place.Lat, place.Lng);
                    CenterMapOnLocation(place.Lat, place.Lng);
                }
            }
        }

        private void OnPlaceClicked(object? sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is string placeName)
            {
                var place = _nearbyPlaces.FirstOrDefault(p => p.Name == placeName) ?? 
                           _allPlaces.FirstOrDefault(p => p.Name == placeName);
                           
                if (place != null)
                {
                    ShowLocationInfo(place.Name, place.Lat, place.Lng);
                    CenterMapOnLocation(place.Lat, place.Lng);
                }
            }
        }

        private void CenterMapOnLocation(double lat, double lng)
        {
            var js = $"map.setView([{lat.ToString(System.Globalization.CultureInfo.InvariantCulture)}, {lng.ToString(System.Globalization.CultureInfo.InvariantCulture)}], 17);";
            MapWebView.EvaluateJavaScriptAsync(js);
        }

        private void ShowLocationInfo(string name, double lat, double lng)
        {
            _selectedPlaceName = name;
            _selectedLat = lat;
            _selectedLng = lng;

            MainThread.BeginInvokeOnMainThread(() =>
            {
                SelectedPlaceName.Text = name;
                SelectedPlaceCoords.Text = $"Lat: {lat:F6}, Lng: {lng:F6}";
                LocationInfoPanel.IsVisible = true;
            });
        }

        private async void OnGetDirectionsClicked(object? sender, EventArgs e)
        {
            if (_selectedLat.HasValue && _selectedLng.HasValue)
            {
                var url = $"https://www.google.com/maps/dir/?api=1&destination={_selectedLat.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)},{_selectedLng.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)}&origin={_currentLat.ToString(System.Globalization.CultureInfo.InvariantCulture)},{_currentLng.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
                await Launcher.Default.OpenAsync(url);
            }
        }

        private async void OnOpenExternalClicked(object? sender, EventArgs e)
        {
            var url = $"https://www.google.com/maps/search/?api=1&query={_currentLat.ToString(System.Globalization.CultureInfo.InvariantCulture)},{_currentLng.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
            await Launcher.Default.OpenAsync(url);
        }

        private void OnCloseBottomSheetClicked(object? sender, EventArgs e)
        {
            // Hide bottom sheet by reducing height
            // TODO: Implement collapse/expand animation
        }

        private async void OnShareLocationClicked(object? sender, EventArgs e)
        {
            if (_selectedLat.HasValue && _selectedLng.HasValue && !string.IsNullOrEmpty(_selectedPlaceName))
            {
                var text = $"Location: {_selectedPlaceName}\nCoordinates: {_selectedLat.Value:F6}, {_selectedLng.Value:F6}\nhttps://www.google.com/maps/search/?api=1&query={_selectedLat.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)},{_selectedLng.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
                await Share.Default.RequestAsync(new ShareTextRequest { Text = text, Title = "Share Location" });
            }
        }

        private void OnNearbyTabClicked(object? sender, TappedEventArgs e)
        {
            ShowNearbyPanel();
        }

        private async void ShowNearbyPanel()
        {
            if (NearbyPanel == null) return;
            
            NearbyPanel.IsVisible = true;
            await NearbyPanel.TranslateTo(0, 0, 300, Easing.CubicOut);
        }

        private async void HideNearbyPanel()
        {
            if (NearbyPanel == null) return;
            
            await NearbyPanel.TranslateTo(0, 280, 300, Easing.CubicIn);
            NearbyPanel.IsVisible = false;
        }

        private async void OnCloseDirectionsClicked(object? sender, EventArgs e)
        {
            if (DirectionsPanel == null) return;
            
            await DirectionsPanel.TranslateTo(0, 200, 300, Easing.CubicIn);
            DirectionsPanel.IsVisible = false;
        }

        private async void ShowDirectionsPanel()
        {
            if (DirectionsPanel == null) return;
            
            DirectionsPanel.IsVisible = true;
            await DirectionsPanel.TranslateTo(0, 0, 300, Easing.CubicOut);
        }

        private void OnStartNavigationClicked(object? sender, EventArgs e)
        {
            OnGetDirectionsClicked(sender, e);
        }

        private void OnCloseInfoPanelClicked(object? sender, EventArgs e)
        {
            HideLocationInfoPanel();
        }

        private async void HideLocationInfoPanel()
        {
            if (LocationInfoPanel == null) return;
            
            await LocationInfoPanel.TranslateTo(0, 300, 250, Easing.CubicIn);
            LocationInfoPanel.IsVisible = false;
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            MapWebView.Navigated -= OnMapNavigated;
        }
    }

    public class PlaceInfo
    {
        public string Name { get; set; }
        public double Lat { get; set; }
        public double Lng { get; set; }
        public string Type { get; set; }

        public PlaceInfo(string name, double lat, double lng, string type)
        {
            Name = name;
            Lat = lat;
            Lng = lng;
            Type = type;
        }
    }
}
