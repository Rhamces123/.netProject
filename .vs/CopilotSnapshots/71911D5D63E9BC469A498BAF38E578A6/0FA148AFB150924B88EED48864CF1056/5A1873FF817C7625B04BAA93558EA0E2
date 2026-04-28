using Microsoft.Extensions.Logging;
using System.Diagnostics;
using MauiAppproject.Services;

namespace MauiAppproject
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Configure services
            builder.Services.AddSingleton<ReportService>();

            // Always enable debug logging
            builder.Logging.AddDebug();
            builder.Logging.SetMinimumLevel(LogLevel.Debug);

            var app = builder.Build();

            // Initialize ReportService on app startup
            try
            {
                Debug.WriteLine("[LOG] MauiProgram - Initializing ReportService");
                var reportService = app.Services.GetRequiredService<ReportService>();
                var reportCount = reportService.GetAllReports().Count;
                Debug.WriteLine($"[LOG] MauiProgram - ReportService initialized with {reportCount} reports");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] MauiProgram - Failed to initialize ReportService: {ex}");
            }

            // Handle unhandled exceptions
            AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
            {
                if (args.ExceptionObject is Exception ex)
                {
                    Debug.WriteLine($"[CRITICAL] Unhandled exception: {ex}");
                }
            };

            TaskScheduler.UnobservedTaskException += (sender, args) =>
            {
                Debug.WriteLine($"[TASK ERROR] {args.Exception?.Message}");
                args.SetObserved();
            };

            return app;
        }
    }
}
