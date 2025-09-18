namespace CelebrationPortal.API.DTOs

{

    public class WishRequest

    {

        public string RecipientEmpId { get; set; } = string.Empty;

        public string Occasion { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public string SenderUsername { get; set; } = string.Empty;

    }

}
 