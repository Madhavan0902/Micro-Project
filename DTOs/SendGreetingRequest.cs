namespace CelebrationPortal.API.DTOs
{
    public class SendGreetingRequest
    {
        public string EmpId { get; set; } = string.Empty;   // Receiver employee ID
        public int? TemplateId { get; set; }                // Optional: Greeting template id
        public string? Occasion { get; set; }               // e.g. "Birthday", "Anniversary"
        public string? Message { get; set; }                // Optional custom message
    }
}
