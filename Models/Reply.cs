using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations.Schema;

namespace CelebrationPortal.API.Models

{

    public class Reply

    {

        [Key]

        public int Id { get; set; }

        [Required]

        public int WishId { get; set; }

        [Required]

        public string ReplierUsername { get; set; } = string.Empty;

        [Required]

        public string Message { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey("WishId")]

        public Wish Wish { get; set; } = null!;

    }

}
 