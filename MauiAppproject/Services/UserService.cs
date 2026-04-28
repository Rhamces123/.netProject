using MauiAppproject.Models;
using SQLite;

namespace MauiAppproject.Services
{
    public class UserService
    {
        private static UserService? _instance;
        public static UserService Instance => _instance ??= new UserService();

        private SQLiteAsyncConnection? _db;

        private UserService() { }

        public async Task InitAsync()
        {
            if (_db != null) return;
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "EmergencyReports.db3");
            _db = new SQLiteAsyncConnection(dbPath);
            await _db.CreateTableAsync<User>();
        }

        public async Task<User?> RegisterAsync(User user)
        {
            await InitAsync();
            // Check duplicate email
            var existing = await _db!.Table<User>().Where(u => u.Email.ToLower() == user.Email.ToLower()).FirstOrDefaultAsync();
            if (existing != null)
            {
                System.Diagnostics.Debug.WriteLine($"[UserService] Register failed: email {user.Email} already exists.");
                return null;
            }

            var result = await _db.InsertAsync(user);
            System.Diagnostics.Debug.WriteLine($"[UserService] Insert result: {result} for user {user.Email}");
            return user;
        }

        public async Task<User?> LoginAsync(string email, string password)
        {
            await InitAsync();
            var hash = User.HashPassword(password);
            System.Diagnostics.Debug.WriteLine($"[UserService] Login attempt for {email}");
            System.Diagnostics.Debug.WriteLine($"[UserService] Computed hash: {hash}");
            
            // Get all users for debugging
            var allUsers = await _db!.Table<User>().ToListAsync();
            System.Diagnostics.Debug.WriteLine($"[UserService] Total users in DB: {allUsers.Count}");
            foreach (var u in allUsers)
            {
                System.Diagnostics.Debug.WriteLine($"[UserService] User: {u.Email}, Hash: {u.PasswordHash}");
            }
            
            var user = await _db!.Table<User>()
                .Where(u => u.Email.ToLower() == email.ToLower() && u.PasswordHash == hash)
                .FirstOrDefaultAsync();

            if (user != null)
            {
                System.Diagnostics.Debug.WriteLine($"[UserService] Login success: userId {user.Id}");
                user.LastLoginAt = DateTime.Now;
                await _db.UpdateAsync(user);
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("[UserService] Login failed: no matching user found");
                // Check if email exists with different password
                var userByEmail = await _db.Table<User>().Where(u => u.Email.ToLower() == email.ToLower()).FirstOrDefaultAsync();
                if (userByEmail != null)
                {
                    System.Diagnostics.Debug.WriteLine($"[UserService] User found but password mismatch!");
                    System.Diagnostics.Debug.WriteLine($"[UserService] Expected hash: {userByEmail.PasswordHash}");
                    System.Diagnostics.Debug.WriteLine($"[UserService] Actual hash: {hash}");
                }
            }
            return user;
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            await InitAsync();
            return await _db!.Table<User>().Where(u => u.Id == id).FirstOrDefaultAsync();
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            await InitAsync();
            return await _db!.Table<User>().Where(u => u.Email.ToLower() == email.ToLower()).FirstOrDefaultAsync();
        }

        public async Task UpdateUserAsync(User user)
        {
            await InitAsync();
            await _db!.UpdateAsync(user);
        }

        public async Task<int> GetTotalUsersAsync()
        {
            await InitAsync();
            return await _db.Table<User>().CountAsync();
        }
    }
}
