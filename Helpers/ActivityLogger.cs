using CelebrationPortal.API.Data;
using CelebrationPortal.API.Models;

namespace CelebrationPortal.API.Helpers
{
    public class ActivityLogger
    {
        private readonly CelebrationDbContext _db;

        public ActivityLogger(CelebrationDbContext db)
        {
            _db = db;
        }

        public void Log(string empId, string username, string role,
                        string action, string? targetEmpId = null,
                        string? targetName = null, string? message = null)
        {
            var activity = new UserActivity
            {
                EmpId = empId,
                Username = username,
                Role = role,
                Action = action,
                TargetEmpId = targetEmpId,
                TargetName = targetName,
                Message = message,
                Timestamp = DateTime.Now
            };

            _db.UserActivities.Add(activity);
            _db.SaveChanges();
        }
    }
}
