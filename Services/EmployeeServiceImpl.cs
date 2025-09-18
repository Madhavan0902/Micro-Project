using CelebrationPortal.API.DTOs;
using CelebrationPortal.API.Data;
using CelebrationPortal.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CelebrationPortal.API.Services
{
    public class EmployeeServiceImpl : IEmployeeService
    {
        private readonly CelebrationDbContext _db;
        private readonly IPasswordHasher<Employee> _passwordHasher;
        private readonly ILogger<EmployeeServiceImpl> _logger;

        public EmployeeServiceImpl(CelebrationDbContext db, ILogger<EmployeeServiceImpl> logger)
        {
            _db = db;
            _passwordHasher = new PasswordHasher<Employee>();
            _logger = logger;
        }

        /// <summary>
        /// Validates user credentials and logs login attempt.
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public async Task<Employee?> ValidateUserAsync(string username, string password)
        {
            var emp = await _db.Employees.FirstOrDefaultAsync(e => e.Username == username);
            if (emp == null || string.IsNullOrEmpty(emp.Password)) return null;

            var result = _passwordHasher.VerifyHashedPassword(emp, emp.Password, password);
            if (result == PasswordVerificationResult.Failed) return null;
            if (!emp.IsActive) return null;

            _db.LoginLogs.Add(new LoginLog
            {
                EmpId = emp.EmpId,
                Username = emp.Username,
                Role = emp.Role,
                LoginTime = DateTime.Now
            });
            await _db.SaveChangesAsync();

            return emp;
        }

        /// <summary>
        /// Verifies OTP for password reset.
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        public async Task<bool> VerifyOtpAsync(OtpVerifyRequest req)
        {
            var emp = await _db.Employees.FirstOrDefaultAsync(e => e.Username == req.Username);
            if (emp == null) return false;

            if (emp.OtpCode == req.Otp)
            {
                emp.OtpCode = null;
                await _db.SaveChangesAsync();
                return true;
            }
            return false;
        }

        /// <summary>
        /// Sets a new password for the employee after OTP verification.
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        public async Task<bool> SetPasswordAsync(SetPasswordRequest req)
        {
            var emp = await _db.Employees.FirstOrDefaultAsync(e => e.Username == req.Username);
            if (emp == null) return false;

            if (req.NewPassword != req.ConfirmPassword) return false;

            emp.Password = _passwordHasher.HashPassword(emp, req.NewPassword);
            emp.IsActive = true;
            emp.OtpCode = null;

            await _db.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Submits employee details for the first time.
        /// </summary>
        /// <param name="empId"></param>
        /// <param name="req"></param>
        /// <returns></returns>
        public async Task<bool> SubmitDetailsAsync(string empId, EmployeeDetailsDto req)
        {
            if (_db.EmployeeDetails.Any(e => e.EmpId == empId))
                return false;

            var details = new EmployeeDetails
            {
                EmpId = empId,
                Name = req.Name,
                Department = req.Department,
                TeamNo = req.TeamNo,
                Location = req.Location,
                DateOfBirth = req.DateOfBirth,
                DateOfJoining = req.DateOfJoining,
                Email = req.Email,
                Status = "Pending",
                IsVerifiedByHR = false
            };

            _db.EmployeeDetails.Add(details);
            await _db.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Gets employee profile details by username.
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public EmployeeDetails? GetProfile(string username)
        {
            var emp = _db.Employees.FirstOrDefault(e => e.Username == username);
            if (emp == null) return null;

            return _db.EmployeeDetails.FirstOrDefault(d => d.EmpId == emp.EmpId);
        }

        /// <summary>
        /// Gets employee profile details by employee ID.
        /// </summary>
        /// <param name="empId"></param>
        /// <returns></returns>
        public EmployeeDetails? GetProfileByEmpId(string empId)
        {
            if (string.IsNullOrEmpty(empId)) return null;
            return _db.EmployeeDetails.FirstOrDefault(e => e.EmpId == empId);
        }

        /// <summary>
        /// Updates employee details.
        /// </summary>
        /// <param name="empId"></param>
        /// <param name="req"></param>
        /// <returns></returns>
        public async Task<bool> UpdateDetailsAsync(string empId, EmployeeDetailsDto req)
        {
            var details = await _db.EmployeeDetails.FirstOrDefaultAsync(e => e.EmpId == empId);
            if (details == null) return false;

            details.Name = req.Name;
            details.Department = req.Department;
            details.TeamNo = req.TeamNo;
            details.Location = req.Location;
            details.Email = req.Email;
            details.DateOfBirth = req.DateOfBirth;
            details.DateOfJoining = req.DateOfJoining;

            await _db.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Gets today's celebrations (birthdays and work anniversaries).
        /// </summary>
        /// <returns></returns>
        public List<CelebrationDto> GetTodayCelebrations()
        {
            var today = DateTime.Today;

            var birthdays = _db.EmployeeDetails
                .Where(e => e.Status == "Approved" &&
                            e.DateOfBirth.Month == today.Month &&
                            e.DateOfBirth.Day == today.Day)
                .Select(e => new CelebrationDto
                {
                    EmpId = e.EmpId,
                    Name = e.Name,
                    Department = e.Department,
                    Occasion = "Birthday",
                    Date = e.DateOfBirth
                });

            var anniversaries = _db.EmployeeDetails
                .Where(e => e.Status == "Approved" &&
                            e.DateOfJoining.Month == today.Month &&
                            e.DateOfJoining.Day == today.Day)
                .Select(e => new CelebrationDto
                {
                    EmpId = e.EmpId,
                    Name = e.Name,
                    Department = e.Department,
                    Occasion = "Work Anniversary",
                    Date = e.DateOfJoining
                });

            return birthdays.Concat(anniversaries).ToList();
        }

        /// <summary>
        /// Gets upcoming celebrations birthdays and work anniversaries within the next 30 days.
        /// </summary>
        /// <returns></returns>
        public List<CelebrationDto> GetUpcomingCelebrations()
        {
            var today = DateTime.Today;

            var upcoming = new List<CelebrationDto>();

            foreach (var e in _db.EmployeeDetails.Where(e => e.Status == "Approved"))
            {
                // Birthday
                var nextBirthday = new DateTime(today.Year, e.DateOfBirth.Month, e.DateOfBirth.Day);
                if (nextBirthday < today) nextBirthday = nextBirthday.AddYears(1);

                if ((nextBirthday - today).TotalDays <= 30)
                {
                    upcoming.Add(new CelebrationDto
                    {
                        EmpId = e.EmpId,
                        Name = e.Name,
                        Department = e.Department,
                        Occasion = "Birthday",
                        Date = e.DateOfBirth
                    });
                }

                // Anniversary
                var nextAnniversary = new DateTime(today.Year, e.DateOfJoining.Month, e.DateOfJoining.Day);
                if (nextAnniversary < today) nextAnniversary = nextAnniversary.AddYears(1);

                if ((nextAnniversary - today).TotalDays <= 30)
                {
                    upcoming.Add(new CelebrationDto
                    {
                        EmpId = e.EmpId,
                        Name = e.Name,
                        Department = e.Department,
                        Occasion = "Work Anniversary",
                        Date = e.DateOfJoining
                    });
                }
            }

            return upcoming;
        }

        /// <summary>
        /// Filters celebrations by department and/or location.
        /// </summary>
        /// <param name="department"></param>
        /// <returns></returns>
        public List<EmployeeDetails> GetEmployeesByDepartment(string department)
        {
            return _db.EmployeeDetails
                .Where(e => e.Status == "Approved" && e.Department == department)
                .ToList();
        }
    }
}
