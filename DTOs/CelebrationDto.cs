namespace CelebrationPortal.API.DTOs
{
    public class CelebrationDto
    {
        public string EmpId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Occasion { get; set; } = string.Empty; 
        public DateTime Date { get; set; }
    }
}
