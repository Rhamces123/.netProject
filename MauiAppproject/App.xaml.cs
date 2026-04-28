using Microsoft.Extensions.DependencyInjection;

namespace MauiAppproject
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Check login state
            var userId = Preferences.Get("LoggedInUserId", -1);
            Page startPage = (userId != -1) ? new AppShell() : new NavigationPage(new LoginPage());
            return new Window(startPage);
        }
    }
}