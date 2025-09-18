namespace CelebrationPortal.API.Models
{
    public class HrAdmin
    {
        public int HRAdminID { get; set; }   
        public string EmpId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public int RoleID { get; set; }   
    }
}
