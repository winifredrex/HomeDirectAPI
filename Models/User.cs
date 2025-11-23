using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HomeDirectAPI.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Column("first_name")]
        public string First_Name { get; set; } = null!;

        [Required]
        [Column("last_name")]
        public string Last_Name { get; set; } = null!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;

        [Required]
        public DateTime Created_At { get; set; } = DateTime.UtcNow;

        // Profile fields
        public string? Role { get; set; }          // tenant or landlord
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Bio { get; set; }
        public string? ProfileImageUrl { get; set; }

        public bool Completed { get; set; } = false;
    }
}
