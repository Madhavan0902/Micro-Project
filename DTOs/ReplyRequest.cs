namespace CelebrationPortal.API.DTOs

{

    public class ReplyRequest

    {

        public int WishId { get; set; }

        public string ReplierUsername { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

    }

}
 