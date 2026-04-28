using SQLite;
using System.ComponentModel.DataAnnotations;
using MaxLengthAttr = System.ComponentModel.DataAnnotations.MaxLengthAttribute;

namespace MauiAppproject.Models
{
    [Table("Users")]
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull, MaxLengthAttr(100)]
        public string FullName { get; set; } = string.Empty;

        [NotNull, MaxLengthAttr(150)]
        public string Email { get; set; } = string.Empty;

        [NotNull, MaxLengthAttr(100)]
        public string PasswordHash { get; set; } = string.Empty;

        [NotNull, MaxLengthAttr(20)]
        public string Phone { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        [MaxLengthAttr(500)]
        public string ProfileImagePath { get; set; } = string.Empty;

        public DateTime? LastLoginAt { get; set; }

        // Helper to hash password (simple SHA for demo; use BCrypt in production)
        public static string HashPassword(string password)
        {
            return System.Convert.ToBase64String(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(password)));
        }

        public bool VerifyPassword(string password)
        {
            return PasswordHash == HashPassword(password);
        }
    }
}
