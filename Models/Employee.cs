using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CelebrationPortal.API.Models
{
    public class Employee
    {
        [Key]
        [MaxLength(255)]
        public string EmpId { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string EmpName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Password { get; set; } 

        [MaxLength(50)]
        public string? OtpCode { get; set; }

        [Required, MaxLength(50)]
        public string Role { get; set; } = "Employee";

        public bool IsActive { get; set; } = false;

        // 🔗 Navigation
        public ICollection<EmployeeDetails> EmployeeDetails { get; set; } = new List<EmployeeDetails>();
    }
}
