namespace CelebrationPortal.API.DTOs
{
    public class CreateEmployeeRequest
    {
        public string EmpName { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
    }
}
