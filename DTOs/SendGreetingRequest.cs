namespace CelebrationPortal.API.DTOs
{
    public class SendGreetingRequest
    {
        public string EmpId { get; set; } = string.Empty;   
        public int? TemplateId { get; set; }                
        public string? Occasion { get; set; }               
        public string? Message { get; set; }                
    }
}
