using System;
using System.ComponentModel.DataAnnotations;

namespace UserManagementApp.Models
{
    public enum UserStatus
    {
        Unverified,
        Active,
        Blocked
    }

    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public UserStatus Status { get; set; } = UserStatus.Unverified;

        public DateTime? LastLogin { get; set; }

        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

        public string? EmailVerificationToken { get; set; }

        public DateTime? EmailVerificationTokenExpiry { get; set; }
    }
}