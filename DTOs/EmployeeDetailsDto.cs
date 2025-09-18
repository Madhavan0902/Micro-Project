namespace CelebrationPortal.API.DTOs
{
    public class EmployeeDetailsDto
    {
        public string EmpId { get; set; } = string.Empty;   // 🔑 Needed to map with Employee

        public string Name { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public string TeamNo { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        public DateTime DateOfJoining { get; set; }

        public string Email { get; set; } = string.Empty;

        // ✅ New fields for approval tracking
        public string Status { get; set; } = "Pending";     // Pending / Approved / Rejected
        public bool IsVerifiedByHR { get; set; } = false;   // HR verification
    }
}
