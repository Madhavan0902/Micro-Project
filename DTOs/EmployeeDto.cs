namespace CelebrationPortal.API.DTOs
{
    public class EmployeeDto
    {
        public string EmpId { get; set; } = string.Empty;
        public string EmpName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
