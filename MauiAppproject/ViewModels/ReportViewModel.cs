using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiAppproject.Models;
using MauiAppproject.Services;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace MauiAppproject.ViewModels
{
    public partial class ReportViewModel : ObservableObject
    {
        private readonly IReportService _reportService;

        [ObservableProperty]
        private ObservableCollection<IncidentReport> _reports = new();

        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private bool _isEmpty;

        [ObservableProperty]
        private string _statusMessage = string.Empty;

        [ObservableProperty]
        private Command? _backCommand;

        public ReportViewModel() : this(ReportServicePro.Instance)
        {
        }

        public ReportViewModel(IReportService reportService)
        {
            _reportService = reportService;
            _reportService.ReportAdded += OnReportAdded;
            _reportService.ReportUpdated += OnReportUpdated;
            _reportService.ReportDeleted += OnReportDeleted;
        }

        [RelayCommand]
        public async Task LoadReportsAsync()
        {
            try
            {
                IsLoading = true;
                StatusMessage = "Loading reports...";

                Debug.WriteLine("[ReportViewModel] Loading reports...");
                
                var reports = await _reportService.GetReportsAsync();
                
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    Reports.Clear();
                    foreach (var report in reports)
                    {
                        Reports.Add(report);
                    }
                    
                    IsEmpty = Reports.Count == 0;
                    StatusMessage = Reports.Count == 0 
                        ? "No reports submitted yet" 
                        : $"{Reports.Count} report{(Reports.Count == 1 ? "" : "s")} submitted";
                    
                    Debug.WriteLine($"[ReportViewModel] Loaded {Reports.Count} reports");
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportViewModel ERROR] LoadReports: {ex.Message}");
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    StatusMessage = "Failed to load reports";
                });
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private async Task RefreshReportsAsync()
        {
            try
            {
                IsLoading = true;
                StatusMessage = "Refreshing...";

                Debug.WriteLine("[ReportViewModel] Refreshing reports...");
                
                await _reportService.RefreshReportsAsync();
                await LoadReportsAsync();
                
                Debug.WriteLine("[ReportViewModel] Reports refreshed");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportViewModel ERROR] RefreshReports: {ex.Message}");
                StatusMessage = "Failed to refresh reports";
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private async Task AddReportAsync(IncidentReport report)
        {
            try
            {
                if (report == null)
                {
                    Debug.WriteLine("[ReportViewModel] AddReport: report is null");
                    return;
                }

                IsLoading = true;
                StatusMessage = "Submitting report...";

                Debug.WriteLine($"[ReportViewModel] Adding report: {report.IncidentType}");

                var success = await _reportService.AddReportAsync(report);
                
                if (success)
                {
                    StatusMessage = "Report submitted successfully!";
                    Debug.WriteLine($"[ReportViewModel] Report added: {report.ReferenceNumber}");
                }
                else
                {
                    StatusMessage = "Failed to submit report";
                    Debug.WriteLine("[ReportViewModel] Failed to add report");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportViewModel ERROR] AddReport: {ex.Message}");
                StatusMessage = "Error submitting report";
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private async Task DeleteReportAsync(IncidentReport report)
        {
            try
            {
                if (report == null) return;

                IsLoading = true;
                StatusMessage = "Deleting report...";

                Debug.WriteLine($"[ReportViewModel] Deleting report: {report.ReferenceNumber}");

                var success = await _reportService.DeleteReportAsync(report.Id);
                
                if (success)
                {
                    StatusMessage = "Report deleted successfully!";
                    Debug.WriteLine($"[ReportViewModel] Report deleted: {report.ReferenceNumber}");
                }
                else
                {
                    StatusMessage = "Failed to delete report";
                    Debug.WriteLine("[ReportViewModel] Failed to delete report");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportViewModel ERROR] DeleteReport: {ex.Message}");
                StatusMessage = "Error deleting report";
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private async Task ClearAllDataAsync()
        {
            try
            {
                bool confirm = await Shell.Current.DisplayAlert(
                    "Clear All Data",
                    "Are you sure you want to delete all reports? This action cannot be undone.",
                    "Delete All",
                    "Cancel");

                if (confirm)
                {
                    IsLoading = true;
                    StatusMessage = "Clearing all reports...";

                    Debug.WriteLine("[ReportViewModel] Clearing all reports...");

                    // Use the service method to delete all reports
                    var success = false;
                    if (_reportService is ReportServicePro service)
                    {
                        success = await service.DeleteAllReportsAsync();
                    }

                    // Refresh the reports list
                    await LoadReportsAsync();

                    if (success)
                    {
                        StatusMessage = "All reports deleted successfully";
                        Debug.WriteLine("[ReportViewModel] All reports cleared successfully");
                    }
                    else
                    {
                        StatusMessage = "No reports to delete or deletion failed";
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportViewModel ERROR] ClearAllData: {ex.Message}");
                StatusMessage = "Failed to clear reports";
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private async Task AddTestDataAsync()
        {
            try
            {
                IsLoading = true;
                StatusMessage = "Adding test data...";

                Debug.WriteLine("[ReportViewModel] Adding test data...");

                if (_reportService is ReportServicePro service)
                {
                    var success = await service.AddSampleTestDataAsync();
                    
                    if (success)
                    {
                        StatusMessage = "Test data added successfully!";
                        await LoadReportsAsync();
                    }
                    else
                    {
                        StatusMessage = "Failed to add test data";
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportViewModel ERROR] AddTestData: {ex.Message}");
                StatusMessage = "Error adding test data";
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private async Task ShowDatabaseStatsAsync()
        {
            try
            {
                if (_reportService is ReportServicePro service)
                {
                    var stats = await service.GetDatabaseStatsAsync();
                    StatusMessage = stats;
                    Debug.WriteLine($"[ReportViewModel] Database stats: {stats}");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportViewModel ERROR] ShowDatabaseStats: {ex.Message}");
                StatusMessage = "Error getting database stats";
            }
        }

        private void OnReportAdded(object? sender, IncidentReport report)
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                try
                {
                    Debug.WriteLine($"[ReportViewModel] ReportAdded event: {report.ReferenceNumber}");
                    await LoadReportsAsync();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[ReportViewModel ERROR] OnReportAdded: {ex.Message}");
                }
            });
        }

        private void OnReportUpdated(object? sender, IncidentReport report)
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                try
                {
                    Debug.WriteLine($"[ReportViewModel] ReportUpdated event: {report.ReferenceNumber}");
                    await LoadReportsAsync();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[ReportViewModel ERROR] OnReportUpdated: {ex.Message}");
                }
            });
        }

        private void OnReportDeleted(object? sender, int reportId)
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                try
                {
                    Debug.WriteLine($"[ReportViewModel] ReportDeleted event: ID {reportId}");
                    await LoadReportsAsync();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[ReportViewModel ERROR] OnReportDeleted: {ex.Message}");
                }
            });
        }

        public void Cleanup()
        {
            if (_reportService != null)
            {
                _reportService.ReportAdded -= OnReportAdded;
                _reportService.ReportUpdated -= OnReportUpdated;
                _reportService.ReportDeleted -= OnReportDeleted;
            }
        }
    }
}
