using System.ComponentModel.DataAnnotations;
namespace CelebrationPortal.API.Models
{
    public class Wish
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string SenderUsername { get; set; } = string.Empty;
        [Required]
        public string RecipientEmpId { get; set; } = string.Empty; 
        [Required]
        public string Occasion { get; set; } = string.Empty; 
        [Required]
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public ICollection<Reply> Replies { get; set; } = new List<Reply>();
    }
}
 