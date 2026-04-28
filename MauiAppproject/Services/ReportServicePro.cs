using MauiAppproject.Models;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace MauiAppproject.Services
{
    public interface IReportService
    {
        Task<ObservableCollection<IncidentReport>> GetReportsAsync();
        Task<IncidentReport?> GetReportByIdAsync(int id);
        Task<bool> AddReportAsync(IncidentReport report);
        Task<bool> UpdateReportAsync(IncidentReport report);
        Task<bool> DeleteReportAsync(int id);
        Task RefreshReportsAsync();
        event EventHandler<IncidentReport>? ReportAdded;
        event EventHandler<IncidentReport>? ReportUpdated;
        event EventHandler<int>? ReportDeleted;
    }

    public class ReportServicePro : IReportService
    {
        private readonly DatabaseService _database;
        private ObservableCollection<IncidentReport> _reports = new();
        private bool _isInitialized = false;

        public static ReportServicePro Instance { get; } = new ReportServicePro();

        public event EventHandler<IncidentReport>? ReportAdded;
        public event EventHandler<IncidentReport>? ReportUpdated;
        public event EventHandler<int>? ReportDeleted;

        private ReportServicePro()
        {
            _database = DatabaseService.Instance;
        }

        private async Task EnsureInitializedAsync()
        {
            if (_isInitialized) return;

            try
            {
                Debug.WriteLine("[ReportService] Initializing...");
                await RefreshReportsAsync();
                _isInitialized = true;
                Debug.WriteLine($"[ReportService] Initialized with {_reports.Count} reports");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportService ERROR] Initialization failed: {ex.Message}");
                throw;
            }
        }

        public async Task<ObservableCollection<IncidentReport>> GetReportsAsync()
        {
            await EnsureInitializedAsync();
            Debug.WriteLine($"[ReportService] Returning {_reports.Count} reports");
            return _reports;
        }

        public async Task<IncidentReport?> GetReportByIdAsync(int id)
        {
            await EnsureInitializedAsync();
            
            try
            {
                var report = await _database.GetReportByIdAsync(id);
                Debug.WriteLine($"[ReportService] GetReportById({id}): {report != null}");
                return report;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportService ERROR] GetReportById({id}): {ex.Message}");
                return null;
            }
        }

        public async Task<bool> AddReportAsync(IncidentReport report)
        {
            try
            {
                if (report == null)
                {
                    Debug.WriteLine("[ReportService ERROR] AddReport: report is null");
                    return false;
                }

                await EnsureInitializedAsync();

                // Set default values
                if (report.Id == 0)
                {
                    var maxId = _reports.Count > 0 ? _reports.Max(r => r.Id) : 0;
                    report.Id = maxId + 1;
                }

                if (string.IsNullOrEmpty(report.ReferenceNumber))
                {
                    report.ReferenceNumber = $"INC-{report.Id:D3}";
                }

                if (report.SubmittedAt == default)
                {
                    report.SubmittedAt = DateTime.Now;
                }

                if (string.IsNullOrEmpty(report.Status))
                {
                    report.Status = "Submitted";
                }

                // Add to database
                var result = await _database.AddReportAsync(report);
                
                if (result > 0)
                {
                    // Add to collection
                    _reports.Insert(0, report);
                    
                    Debug.WriteLine($"[ReportService] Added report: {report.ReferenceNumber}");
                    ReportAdded?.Invoke(this, report);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportService ERROR] AddReport: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateReportAsync(IncidentReport report)
        {
            try
            {
                if (report == null)
                {
                    Debug.WriteLine("[ReportService ERROR] UpdateReport: report is null");
                    return false;
                }

                await EnsureInitializedAsync();

                var result = await _database.UpdateReportAsync(report);
                
                if (result > 0)
                {
                    // Update in collection
                    var existingReport = _reports.FirstOrDefault(r => r.Id == report.Id);
                    if (existingReport != null)
                    {
                        var index = _reports.IndexOf(existingReport);
                        _reports[index] = report;
                    }
                    
                    Debug.WriteLine($"[ReportService] Updated report: {report.ReferenceNumber}");
                    ReportUpdated?.Invoke(this, report);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportService ERROR] UpdateReport: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteReportAsync(int id)
        {
            try
            {
                await EnsureInitializedAsync();

                var result = await _database.DeleteReportAsync(id);
                
                if (result > 0)
                {
                    // Remove from collection
                    var report = _reports.FirstOrDefault(r => r.Id == id);
                    if (report != null)
                    {
                        _reports.Remove(report);
                    }
                    
                    Debug.WriteLine($"[ReportService] Deleted report: ID {id}");
                    ReportDeleted?.Invoke(this, id);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportService ERROR] DeleteReport: {ex.Message}");
                return false;
            }
        }

        public async Task RefreshReportsAsync()
        {
            try
            {
                Debug.WriteLine("[ReportService] Refreshing reports from database...");
                
                var reports = await _database.GetReportsAsync();
                
                _reports.Clear();
                foreach (var report in reports)
                {
                    _reports.Add(report);
                }
                
                Debug.WriteLine($"[ReportService] Refreshed {_reports.Count} reports");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportService ERROR] RefreshReports: {ex.Message}");
                _reports.Clear();
            }
        }

        /// <summary>
        /// Delete all reports from the database
        /// </summary>
        public async Task<bool> DeleteAllReportsAsync()
        {
            try
            {
                Debug.WriteLine("[ReportService] Deleting all reports...");
                
                var reports = await GetReportsAsync();
                var deleteCount = 0;

                foreach (var report in reports.ToList())
                {
                    var success = await DeleteReportAsync(report.Id);
                    if (success)
                    {
                        deleteCount++;
                    }
                }

                Debug.WriteLine($"[ReportService] Deleted {deleteCount} reports");
                return deleteCount > 0;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportService ERROR] DeleteAllReports: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Add sample test data for debugging
        /// </summary>
        public async Task<bool> AddSampleTestDataAsync()
        {
            try
            {
                Debug.WriteLine("[ReportService] Adding sample test data...");

                var testReport = new IncidentReport
                {
                    IncidentType = "Fire",
                    Location = "Test Location - Main Street",
                    Status = "Submitted",
                    MediaCount = 0,
                    IconEmoji = "�",
                    SubmittedAt = DateTime.Now.AddHours(-2)
                };

                var result = await AddReportAsync(testReport);
                
                Debug.WriteLine($"[ReportService] Sample test data added: {result}");
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportService ERROR] AddSampleTestData: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Get database statistics for debugging
        /// </summary>
        public async Task<string> GetDatabaseStatsAsync()
        {
            try
            {
                var dbExists = await _database.DatabaseExistsAsync();
                var dbSize = await _database.GetDatabaseSizeAsync();
                var reportCount = _reports.Count;

                return $"DB Exists: {dbExists}, Size: {dbSize} bytes, Reports: {reportCount}";
            }
            catch (Exception ex)
            {
                return $"Error getting stats: {ex.Message}";
            }
        }
    }
}
