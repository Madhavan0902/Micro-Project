namespace CelebrationPortal.API.DTOs
{
    public class EmployeeDetailsDto
    {
        public string EmpId { get; set; } = string.Empty;   

        public string Name { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public string TeamNo { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        public DateTime DateOfJoining { get; set; }

        public string Email { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";     
        public bool IsVerifiedByHR { get; set; } = false;   
    }
}
