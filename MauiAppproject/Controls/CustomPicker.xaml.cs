using System.Collections.ObjectModel;

namespace MauiAppproject.Controls
{
    public partial class CustomPicker : ContentView
    {
        public static readonly BindableProperty ItemsProperty =
            BindableProperty.Create(nameof(Items), typeof(ObservableCollection<string>), typeof(CustomPicker), new ObservableCollection<string>());

        public static readonly BindableProperty SelectedItemProperty =
            BindableProperty.Create(nameof(SelectedItem), typeof(string), typeof(CustomPicker), null, BindingMode.TwoWay);

        public static readonly BindableProperty PlaceholderProperty =
            BindableProperty.Create(nameof(Placeholder), typeof(string), typeof(CustomPicker), "Select an option");

        public ObservableCollection<string> Items
        {
            get => (ObservableCollection<string>)GetValue(ItemsProperty);
            set => SetValue(ItemsProperty, value);
        }

        public string SelectedItem
        {
            get => (string)GetValue(SelectedItemProperty);
            set => SetValue(SelectedItemProperty, value);
        }

        public string Placeholder
        {
            get => (string)GetValue(PlaceholderProperty);
            set => SetValue(PlaceholderProperty, value);
        }

        public event EventHandler<string> SelectionChanged;

        public CustomPicker()
        {
            InitializeComponent();
            Items.CollectionChanged += (s, e) => UpdateOptions();
        }

        private void UpdateOptions()
        {
            OptionsList.Children.Clear();
            
            foreach (var item in Items)
            {
                var frame = new Frame
                {
                    BackgroundColor = Colors.Transparent,
                    Padding = new Thickness(15, 12),
                    HasShadow = false
                };

                var label = new Label
                {
                    Text = item,
                    FontSize = 14,
                    TextColor = Colors.Black,
                    VerticalOptions = LayoutOptions.Center
                };

                frame.Content = label;
                
                var tapGesture = new TapGestureRecognizer();
                tapGesture.Tapped += (s, e) => SelectItem(item);
                frame.GestureRecognizers.Add(tapGesture);
                
                OptionsList.Children.Add(frame);
            }
        }

        private void SelectItem(string item)
        {
            SelectedItem = item;
            SelectedItemLabel.Text = item;
            SelectedItemLabel.TextColor = Colors.Black;
            DropdownFrame.IsVisible = false;
            SelectionChanged?.Invoke(this, item);
        }

        private void OnFrameTapped(object sender, EventArgs e)
        {
            DropdownFrame.IsVisible = !DropdownFrame.IsVisible;
        }

        protected override void OnParentSet()
        {
            base.OnParentSet();
            
            // Close dropdown when tapping outside
            if (Parent != null)
            {
                var parentGesture = new TapGestureRecognizer();
                parentGesture.Tapped += (s, e) =>
                {
                    if (e.Parameter != this)
                    {
                        DropdownFrame.IsVisible = false;
                    }
                };
            }
        }
    }
}
