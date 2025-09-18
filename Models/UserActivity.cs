using System.ComponentModel.DataAnnotations;

namespace CelebrationPortal.API.Models
{
    public class UserActivity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string EmpId { get; set; } = string.Empty;

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = string.Empty;

        public string Action { get; set; } = string.Empty;   
        public string? TargetEmpId { get; set; }             
        public string? TargetName { get; set; }              
        public string? Message { get; set; }                 
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}
