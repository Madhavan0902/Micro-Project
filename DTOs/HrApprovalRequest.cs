namespace CelebrationPortal.API.DTOs
{
    public class HrApprovalRequest
    {
        public string EmpId { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;   // ✅ Added: Approve or Reject
    }
}
