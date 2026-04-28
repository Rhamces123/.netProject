using SQLite;
using MauiAppproject.Models;
using System.Diagnostics;

namespace MauiAppproject.Services
{
    public class DatabaseService : IAsyncDisposable
    {
        private const string DatabaseName = "EmergencyReports.db3";
        private SQLiteAsyncConnection? _database;
        private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

        public static DatabaseService Instance { get; } = new DatabaseService();

        private DatabaseService() { }

        private async Task<SQLiteAsyncConnection> GetDatabaseAsync()
        {
            if (_database != null)
                return _database;

            await _semaphore.WaitAsync();
            try
            {
                if (_database != null)
                    return _database;

                var databasePath = GetDatabasePath();
                Debug.WriteLine($"[DB] Initializing database at: {databasePath}");

                _database = new SQLiteAsyncConnection(databasePath, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.FullMutex);

                await _database.CreateTableAsync<IncidentReport>();
                Debug.WriteLine("[DB] Database initialized and IncidentReport table created");

                return _database;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        private string GetDatabasePath()
        {
            try
            {
                // Use FileSystem.AppDataDirectory for proper persistence
                var appDataDirectory = FileSystem.AppDataDirectory;
                var databasePath = Path.Combine(appDataDirectory, DatabaseName);
                
                Debug.WriteLine($"[DB] Database path: {databasePath}");
                Debug.WriteLine($"[DB] AppDataDirectory exists: {Directory.Exists(appDataDirectory)}");
                
                // Ensure directory exists
                if (!Directory.Exists(appDataDirectory))
                {
                    Directory.CreateDirectory(appDataDirectory);
                    Debug.WriteLine($"[DB] Created AppDataDirectory: {appDataDirectory}");
                }

                return databasePath;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DB ERROR] Failed to get database path: {ex.Message}");
                throw;
            }
        }

        public async Task<List<IncidentReport>> GetReportsAsync()
        {
            try
            {
                var db = await GetDatabaseAsync();
                var reports = await db.Table<IncidentReport>()
                    .OrderByDescending(r => r.SubmittedAt)
                    .ToListAsync();
                
                Debug.WriteLine($"[DB] Retrieved {reports.Count} reports from database");
                return reports;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DB ERROR] Failed to get reports: {ex.Message}");
                return new List<IncidentReport>();
            }
        }

        public async Task<IncidentReport?> GetReportByIdAsync(int id)
        {
            try
            {
                var db = await GetDatabaseAsync();
                var report = await db.Table<IncidentReport>()
                    .FirstOrDefaultAsync(r => r.Id == id);
                
                Debug.WriteLine($"[DB] Retrieved report {id}: {report != null}");
                return report;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DB ERROR] Failed to get report {id}: {ex.Message}");
                return null;
            }
        }

        public async Task<int> AddReportAsync(IncidentReport report)
        {
            try
            {
                if (report.Id == 0)
                {
                    var database = await GetDatabaseAsync();
                    var reports = await database.Table<IncidentReport>().ToListAsync();
                    var maxId = reports.Count > 0 ? reports.Max(r => r.Id) : 0;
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

                var db = await GetDatabaseAsync();
                var result = await db.InsertOrReplaceAsync(report);
                
                Debug.WriteLine($"[DB] Added report {report.ReferenceNumber} with result: {result}");
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DB ERROR] Failed to add report: {ex.Message}");
                throw;
            }
        }

        public async Task<int> UpdateReportAsync(IncidentReport report)
        {
            try
            {
                var db = await GetDatabaseAsync();
                var result = await db.UpdateAsync(report);
                
                Debug.WriteLine($"[DB] Updated report {report.ReferenceNumber} with result: {result}");
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DB ERROR] Failed to update report: {ex.Message}");
                throw;
            }
        }

        public async Task<int> DeleteReportAsync(int id)
        {
            try
            {
                var db = await GetDatabaseAsync();
                var result = await db.DeleteAsync<IncidentReport>(id);
                
                Debug.WriteLine($"[DB] Deleted report {id} with result: {result}");
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DB ERROR] Failed to delete report: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DatabaseExistsAsync()
        {
            try
            {
                var databasePath = GetDatabasePath();
                var exists = File.Exists(databasePath);
                Debug.WriteLine($"[DB] Database exists: {exists}");
                return exists;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DB ERROR] Failed to check database existence: {ex.Message}");
                return false;
            }
        }

        public async Task<long> GetDatabaseSizeAsync()
        {
            try
            {
                var databasePath = GetDatabasePath();
                if (File.Exists(databasePath))
                {
                    var fileInfo = new FileInfo(databasePath);
                    Debug.WriteLine($"[DB] Database size: {fileInfo.Length} bytes");
                    return fileInfo.Length;
                }
                return 0;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DB ERROR] Failed to get database size: {ex.Message}");
                return 0;
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (_database != null)
            {
                await _database.CloseAsync();
                _database = null;
                Debug.WriteLine("[DB] Database connection closed");
            }
        }
    }
}
