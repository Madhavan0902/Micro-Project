using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CelebrationPortal.API.Models
{
    public class Employee
    {
        [Key]
        [MaxLength(20)]
        public string EmpId { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string EmpName { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Username { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(14)]
        public string? Password { get; set; } 

        [MaxLength(10)]
        public string? OtpCode { get; set; }

        [Required, MaxLength(10)]
        public string Role { get; set; } = "Employee";

        public bool IsActive { get; set; } = false;

        public ICollection<EmployeeDetails> EmployeeDetails { get; set; } = new List<EmployeeDetails>();
    }
}
