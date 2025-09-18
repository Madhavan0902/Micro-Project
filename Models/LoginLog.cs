using System;
using System.ComponentModel.DataAnnotations;

namespace CelebrationPortal.API.Models
{
    public class LoginLog
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(10)]
        public string EmpId { get; set; } = string.Empty;
        [Required]
        [MaxLength(20)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MaxLength(10)]
        public string Role { get; set; } = string.Empty;

        public DateTime LoginTime { get; set; } = DateTime.Now;
    }
}