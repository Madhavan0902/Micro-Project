using System.ComponentModel.DataAnnotations;

namespace CelebrationPortal.API.Models
{
    public class GreetingTemplate
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty; 

        [Required]
        [MaxLength(500)]
        public string Content { get; set; } = string.Empty;
    }
}
