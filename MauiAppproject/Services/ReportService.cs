using MauiAppproject.Models;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Diagnostics;

namespace MauiAppproject.Services
{
    public class ReportService
    {
        private const string ReportsKey = "submitted_reports";
        private static ReportService _instance;
        private ObservableCollection<IncidentReport> _reports;

        public static ReportService Instance
        {
            get
            {
                try
                {
                    if (_instance == null)
                    {
                        _instance = new ReportService();
                        Debug.WriteLine("[LOG] ReportService Instance created");
                    }
                    return _instance;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[ERROR] ReportService.Instance: {ex}");
                    throw;
                }
            }
        }

        private ReportService()
        {
            try
            {
                _reports = new ObservableCollection<IncidentReport>();
                Debug.WriteLine("[LOG] ReportService constructor - Loading reports from preferences");
                LoadReportsFromPreferences();
                Debug.WriteLine($"[LOG] ReportService constructor - Loaded {_reports.Count} reports");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] ReportService constructor: {ex}");
                _reports = new ObservableCollection<IncidentReport>();
            }
        }

        public ObservableCollection<IncidentReport> GetAllReports()
        {
            try
            {
                if (_reports == null)
                {
                    Debug.WriteLine("[WARNING] GetAllReports - _reports is null, creating new collection");
                    _reports = new ObservableCollection<IncidentReport>();
                }
                return _reports;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] GetAllReports: {ex}");
                return new ObservableCollection<IncidentReport>();
            }
        }

        public void AddReport(IncidentReport report)
        {
            try
            {
                if (report == null)
                {
                    Debug.WriteLine("[ERROR] AddReport - report is null");
                    return;
                }

                if (report.Id == 0)
                {
                    report.Id = GetNextId();
                }

                if (string.IsNullOrEmpty(report.ReferenceNumber))
                {
                    report.ReferenceNumber = $"INC-{report.Id:D3}";
                }

                if (report.SubmittedAt == DateTime.MinValue)
                {
                    report.SubmittedAt = DateTime.Now;
                }

                if (_reports == null)
                {
                    _reports = new ObservableCollection<IncidentReport>();
                }

                _reports.Insert(0, report); // Add to the beginning
                Debug.WriteLine($"[LOG] Report added: {report.ReferenceNumber}");
                SaveReportsToPreferences();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] AddReport: {ex}");
            }
        }

        public IncidentReport GetReportById(int id)
        {
            try
            {
                if (_reports == null) return null;
                return _reports.FirstOrDefault(r => r.Id == id);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] GetReportById: {ex}");
                return null;
            }
        }

        public void UpdateReport(IncidentReport report)
        {
            try
            {
                if (report == null || _reports == null) return;

                var existingReport = GetReportById(report.Id);
                if (existingReport != null)
                {
                    var index = _reports.IndexOf(existingReport);
                    _reports[index] = report;
                    SaveReportsToPreferences();
                    Debug.WriteLine($"[LOG] Report updated: {report.ReferenceNumber}");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] UpdateReport: {ex}");
            }
        }

        public void DeleteReport(int id)
        {
            try
            {
                if (_reports == null) return;

                var report = GetReportById(id);
                if (report != null)
                {
                    _reports.Remove(report);
                    SaveReportsToPreferences();
                    Debug.WriteLine($"[LOG] Report deleted: ID {id}");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] DeleteReport: {ex}");
            }
        }

        public void ClearAllReports()
        {
            try
            {
                if (_reports != null)
                {
                    _reports.Clear();
                    SaveReportsToPreferences();
                    Debug.WriteLine("[LOG] All reports cleared");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] ClearAllReports: {ex}");
            }
        }

        private int GetNextId()
        {
            try
            {
                if (_reports == null || _reports.Count == 0) return 1;
                return _reports.Max(r => r.Id) + 1;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] GetNextId: {ex}");
                return 1;
            }
        }

        private void SaveReportsToPreferences()
        {
            try
            {
                if (_reports == null) return;

                var json = JsonSerializer.Serialize(_reports.ToList());
                Preferences.Default.Set(ReportsKey, json);
                Debug.WriteLine($"[LOG] Saved {_reports.Count} reports to preferences");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] SaveReportsToPreferences: {ex.Message}");
                Debug.WriteLine($"[STACK] {ex.StackTrace}");
            }
        }

        private void LoadReportsFromPreferences()
        {
            try
            {
                Debug.WriteLine("[LOG] LoadReportsFromPreferences - Starting");

                if (!Preferences.Default.ContainsKey(ReportsKey))
                {
                    Debug.WriteLine("[LOG] LoadReportsFromPreferences - No saved reports found");
                    return;
                }

                var json = Preferences.Default.Get(ReportsKey, string.Empty);

                if (string.IsNullOrEmpty(json))
                {
                    Debug.WriteLine("[LOG] LoadReportsFromPreferences - JSON is empty");
                    return;
                }

                var reports = JsonSerializer.Deserialize<List<IncidentReport>>(json);

                if (reports != null && reports.Count > 0)
                {
                    _reports = new ObservableCollection<IncidentReport>(reports);
                    Debug.WriteLine($"[LOG] LoadReportsFromPreferences - Loaded {_reports.Count} reports");
                }
                else
                {
                    Debug.WriteLine("[LOG] LoadReportsFromPreferences - Deserialized list is empty");
                }
            }
            catch (JsonException ex)
            {
                Debug.WriteLine($"[ERROR] LoadReportsFromPreferences - JSON parsing error: {ex.Message}");
                _reports = new ObservableCollection<IncidentReport>();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] LoadReportsFromPreferences: {ex.Message}");
                Debug.WriteLine($"[STACK] {ex.StackTrace}");
                _reports = new ObservableCollection<IncidentReport>();
            }
        }

        /// <summary>
        /// Add sample test data for debugging (can be called from HistoryPage)
        /// </summary>
        public void AddSampleTestData()
        {
            try
            {
                Debug.WriteLine("[LOG] AddSampleTestData - Adding test reports");

                var testReport = new IncidentReport
                {
                    Id = GetNextId(),
                    IncidentType = "Fire",
                    Location = "Test Location - Main Street",
                    SubmittedAt = DateTime.Now.AddHours(-2),
                    Status = "Submitted",
                    MediaCount = 0,
                    IconEmoji = "🔥"
                };
                testReport.ReferenceNumber = $"INC-{testReport.Id:D3}";

                _reports.Insert(0, testReport);
                SaveReportsToPreferences();

                Debug.WriteLine($"[LOG] AddSampleTestData - Added test report {testReport.ReferenceNumber}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ERROR] AddSampleTestData: {ex}");
            }
        }
    }
}


