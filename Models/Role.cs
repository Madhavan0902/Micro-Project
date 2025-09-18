using System.ComponentModel.DataAnnotations;

namespace CelebrationPortal.API.Models
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required]
        [MaxLength(50)]
        public string RoleName { get; set; } = string.Empty; 
    }
}
