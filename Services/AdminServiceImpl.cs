using CelebrationPortal.API.DTOs;
using CelebrationPortal.API.Data;
using CelebrationPortal.API.Models;
using CelebrationPortal.API.Helpers;
using Microsoft.EntityFrameworkCore;

namespace CelebrationPortal.API.Services
{
    public class AdminServiceImpl : IAdminService
    {
        private readonly CelebrationDbContext _db;
        private readonly MailService _mail;
        private readonly ActivityLogger _logger;

        public AdminServiceImpl(CelebrationDbContext db, MailService mail, ActivityLogger logger)
        {
            _db = db;
            _mail = mail;
            _logger = logger;
        }

        /// <summary>
        /// Admin login with hardcoded credentials.
        /// </summary> 
        public bool Login(AdminLoginRequest req)
        {
            if (req.Username == "admin" && req.Password == "admin123")
            {
                _db.LoginLogs.Add(new LoginLog
                {
                    EmpId = "ADMIN",
                    Role = "Admin",
                    LoginTime = DateTime.Now
                });
                _db.SaveChanges();

                _logger.Log("ADMIN", "admin", "Admin", "Admin logged in");
                return true;
            }
            return false;
        }

        /// <summary>
        /// Get all employees 
        /// </summary>
        /// <returns></returns>
        public async Task<List<EmployeeDto>> GetAllEmployeesAsync()
        {
            return await _db.Employees
                .Select(e => new EmployeeDto
                {
                    EmpId = e.EmpId,
                    EmpName = e.EmpName,
                    Username = e.Username,
                    Email = e.Email,
                    IsActive = e.IsActive
                })
                .ToListAsync();
        }

        /// <summary>
        /// Generate unique EmpId like EMP001
        /// </summary>
        /// <returns></returns>
        private string GenerateEmpId()
        {
            int count = _db.Employees.Count() + 1;
            return $"EMP{count:D3}"; // EMP001, EMP002...
        }

        /// <summary>
        /// Add new employee and send OTP email
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        public async Task<bool> AddEmployeeAsync(CreateEmployeeRequest req)
        {
            if (_db.Employees.Any(e => e.Username == req.Username || e.Email == req.Email))
                return false;

            var otp = GenerateOtp();

            var emp = new Employee
            {
                EmpId = GenerateEmpId(),
                EmpName = req.EmpName,
                Username = req.Username,
                Email = req.Email,
                OtpCode = otp,
                IsActive = false,
                Role = "Employee",
                Password = null
            };

            _db.Employees.Add(emp);
            await _db.SaveChangesAsync();

            _logger.Log("ADMIN", "admin", "Admin", $"Added new employee", emp.EmpId, emp.EmpName);

            string subject = "🎉 Welcome to HappyDeskZ Portal";
            string body = $@"
                Hi {emp.EmpName},<br><br>
                Your account has been created.<br>
                <b>Username:</b> {emp.Username}<br>
                <b>EmpId:</b> {emp.EmpId}<br>
                <b>OTP:</b> {otp}<br><br>
                Use this OTP to set your password.<br><br>
                Thanks,<br>
                Admin Team
            ";

            await _mail.SendMailAsync(emp.Email, subject, body);
            return true;
        }

        /// <summary>
        /// Activate or Deactivate employee
        /// </summary>
        /// <param name="empId"></param>
        /// <param name="isActive"></param>
        /// <returns></returns>
        public async Task<bool> SetEmployeeStatusAsync(string empId, bool isActive)
        {
            var emp = _db.Employees.FirstOrDefault(e => e.EmpId == empId);
            if (emp == null) return false;

            emp.IsActive = isActive;
            await _db.SaveChangesAsync();

            string action = isActive ? "Activated employee" : "Deactivated employee";
            _logger.Log("ADMIN", "admin", "Admin", action, emp.EmpId, emp.EmpName);

            return true;
        }

        /// <summary>
        /// Get all login logs
        /// </summary>
        /// <returns></returns>
        public List<LoginLog> GetLoginLogs()
        {
            return _db.LoginLogs
                     .OrderByDescending(l => l.LoginTime)
                     .ToList();
        }

        /// <summary>
        /// Get all user activities
        /// </summary>
        /// <returns></returns>
        public List<UserActivity> GetUserActivities()
        {
            return _db.UserActivities
                     .OrderByDescending(u => u.Timestamp)
                     .ToList();
        }

        /// <summary>
        /// Generate numeric OTP of given length
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        private string GenerateOtp(int length = 6)
        {
            const string digits = "0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(digits, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
