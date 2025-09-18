using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CelebrationPortal.API.Models
{
    public class EmployeeDetails
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(10)]
        public string EmpId { get; set; } = string.Empty; 

        [Required, MaxLength(20)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(10)]
        public string Department { get; set; } = string.Empty;

        [MaxLength(10)]
        public string TeamNo { get; set; } = string.Empty;

        [MaxLength(10)]
        public string Location { get; set; } = string.Empty;

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public DateTime DateOfJoining { get; set; }

        [MaxLength(20)]
        public string Email { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending"; 

        public bool IsVerifiedByHR { get; set; } = false;

        [ForeignKey("EmpId")]
        public Employee Employee { get; set; } = null!;
    }
}
