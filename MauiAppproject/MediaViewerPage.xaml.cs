namespace MauiAppproject
{
    public partial class MediaViewerPage : ContentPage
    {
        private string _mediaPath;
        private bool _isVideo;

        public MediaViewerPage(string mediaPath)
        {
            InitializeComponent();
            _mediaPath = mediaPath;
            _isVideo = IsVideoFile(mediaPath);
            
            BuildUI();
        }

        private void BuildUI()
        {
            // Set black background
            BackgroundColor = Colors.Black;

            var grid = new Grid
            {
                RowDefinitions = new RowDefinitionCollection
                {
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Star)
                }
            };

            // Header with close button
            var header = new Grid
            {
                Padding = new Thickness(16),
                ColumnDefinitions = new ColumnDefinitionCollection
                {
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Auto)
                }
            };

            var titleLabel = new Label
            {
                Text = _isVideo ? "Video" : "Image",
                TextColor = Colors.White,
                FontSize = 18,
                FontAttributes = FontAttributes.Bold,
                VerticalOptions = LayoutOptions.Center
            };

            var closeButton = new Button
            {
                Text = "✕",
                BackgroundColor = Colors.Transparent,
                TextColor = Colors.White,
                FontSize = 20,
                WidthRequest = 44,
                HeightRequest = 44
            };
            closeButton.Clicked += OnCloseClicked;

            header.Add(titleLabel, 0, 0);
            header.Add(closeButton, 1, 0);

            // Media content
            if (_isVideo)
            {
                // For videos, show thumbnail and open button
                var videoStack = new VerticalStackLayout
                {
                    Spacing = 20,
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Center
                };

                var playFrame = new Frame
                {
                    BackgroundColor = Color.FromArgb("#80000000"),
                    CornerRadius = 40,
                    Padding = 0,
                    WidthRequest = 80,
                    HeightRequest = 80,
                    HorizontalOptions = LayoutOptions.Center
                };

                var playLabel = new Label
                {
                    Text = "▶",
                    FontSize = 40,
                    TextColor = Colors.White,
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center
                };

                playFrame.Content = playLabel;

                var openButton = new Button
                {
                    Text = "Open Video",
                    BackgroundColor = Color.FromArgb("#FF6B6B"),
                    TextColor = Colors.White,
                    CornerRadius = 10,
                    HeightRequest = 48,
                    WidthRequest = 200
                };
                openButton.Clicked += async (s, e) =>
                {
                    try
                    {
                        await Launcher.Default.OpenAsync(new OpenFileRequest("View Video", new ReadOnlyFile(_mediaPath)));
                    }
                    catch (Exception ex)
                    {
                        await DisplayAlert("Error", $"Failed to open video: {ex.Message}", "OK");
                    }
                };

                var tapGesture = new TapGestureRecognizer();
                tapGesture.Tapped += async (s, e) =>
                {
                    try
                    {
                        await Launcher.Default.OpenAsync(new OpenFileRequest("View Video", new ReadOnlyFile(_mediaPath)));
                    }
                    catch (Exception ex)
                    {
                        await DisplayAlert("Error", $"Failed to open video: {ex.Message}", "OK");
                    }
                };
                playFrame.GestureRecognizers.Add(tapGesture);

                videoStack.Children.Add(playFrame);
                videoStack.Children.Add(openButton);

                grid.Add(header, 0, 0);
                grid.Add(videoStack, 0, 1);
            }
            else
            {
                // For images, show full-screen image with zoom/pan
                var scrollView = new ScrollView
                {
                    Content = new Image
                    {
                        Source = ImageSource.FromFile(_mediaPath),
                        Aspect = Aspect.AspectFit,
                        VerticalOptions = LayoutOptions.Center,
                        HorizontalOptions = LayoutOptions.Center
                    }
                };

                grid.Add(header, 0, 0);
                grid.Add(scrollView, 0, 1);
            }

            Content = grid;
        }

        private bool IsVideoFile(string path)
        {
            var videoExtensions = new[] { ".mp4", ".mov", ".avi", ".mkv", ".wmv", ".flv", ".webm" };
            var ext = Path.GetExtension(path).ToLowerInvariant();
            return videoExtensions.Contains(ext);
        }

        private async void OnCloseClicked(object? sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
