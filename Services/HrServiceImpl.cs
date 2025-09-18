using CelebrationPortal.API.DTOs;
using CelebrationPortal.API.Data;
using CelebrationPortal.API.Models;
using CelebrationPortal.API.Helpers;
using Microsoft.EntityFrameworkCore;

namespace CelebrationPortal.API.Services
{
    public class HrServiceImpl : IHrService
    {
        private readonly CelebrationDbContext _db;
        private readonly MailService _mail;
        private readonly ILogger<HrServiceImpl> _logger;

        public HrServiceImpl(CelebrationDbContext db, MailService mail, ILogger<HrServiceImpl> logger)
        {
            _db = db;
            _mail = mail;
            _logger = logger;
        }

        // === HR LOGIN ===
        public bool Login(HrLoginRequest req)
        {
            var hr = _db.HrAdmins
                .FirstOrDefault(h => h.Email == req.Username || h.Name == req.Username);
            if (hr == null || hr.PasswordHash != req.Password) return false;

            _db.LoginLogs.Add(new LoginLog
            {
                EmpId = "HR001",
                Role = "HR",
                LoginTime = DateTime.Now
            });

            _db.SaveChanges();

            _logger.LogInformation("HR login successful: HR001, Username={Username}", req.Username);
            return true;
        }

        // === PENDING APPROVALS ===
        public List<EmployeeDetails> GetPendingApprovals()
        {
            return _db.EmployeeDetails
                     .Where(e => e.Status == "Pending")
                     .ToList();
        }

        // === APPROVE OR REJECT ===
        public async Task<bool> ApproveOrRejectAsync(HrApprovalRequest req)
        {
            var emp = _db.EmployeeDetails.FirstOrDefault(e => e.EmpId == req.EmpId);
            if (emp == null) return false;

            if (req.Action == "Approved")
            {
                emp.Status = "Approved";
                emp.IsVerifiedByHR = true;
                _logger.LogInformation("HR001 approved employee: {EmpId}", req.EmpId);
            }
            else if (req.Action == "Rejected")
            {
                emp.Status = "Rejected";
                emp.IsVerifiedByHR = false;
                _logger.LogInformation("HR001 rejected employee: {EmpId}", req.EmpId);
            }

            await _db.SaveChangesAsync();
            return true;
        }

        // === TEMPLATES ===
        public async Task<List<GreetingTemplate>> GetTemplatesAsync()
        {
            return await Task.FromResult(_db.GreetingTemplates.ToList());
        }

        public async Task<GreetingTemplate?> AddTemplateAsync(GreetingTemplate template)
        {
            _db.GreetingTemplates.Add(template);
            await _db.SaveChangesAsync();
            return template;
        }

        public async Task<GreetingTemplate?> UpdateTemplateAsync(int id, GreetingTemplate template)
        {
            var existing = _db.GreetingTemplates.FirstOrDefault(t => t.Id == id);
            if (existing == null) return null;

            existing.Title = template.Title;
            existing.Content = template.Content;

            await _db.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteTemplateAsync(int id)
        {
            var t = _db.GreetingTemplates.FirstOrDefault(x => x.Id == id);
            if (t == null) return false;

            _db.GreetingTemplates.Remove(t);
            await _db.SaveChangesAsync();
            return true;
        }

        // === SEND GREETING ===
        public async Task<bool> SendGreetingAsync(SendGreetingRequest req)
        {
            var emp = await _db.EmployeeDetails
                .Include(e => e.Employee)
                .FirstOrDefaultAsync(e => e.EmpId == req.EmpId);

            if (emp == null || emp.Employee == null) return false;

            var template = await _db.GreetingTemplates.FirstOrDefaultAsync(t => t.Id == req.TemplateId);

            string subject, body;

            if (template != null)
            {
                subject = $"🎉 {template.Title} Greeting!";
                body = template.Content.Replace("{Name}", emp.Name);
            }
            else if (!string.IsNullOrEmpty(req.Message))
            {
                subject = "🎉 Greeting from HR";
                body = req.Message;
            }
            else return false;

            await _mail.SendMailAsync(emp.Employee.Email, subject, body);
            _logger.LogInformation("Greeting sent to {EmpId} by HR001", req.EmpId);
            return true;
        }

        // === UPCOMING CELEBRATIONS ===
        public List<EmployeeDetails> GetUpcomingCelebrations()
        {
            var today = DateTime.Today;
            return _db.EmployeeDetails
                     .Where(e => e.DateOfBirth >= today && e.DateOfBirth <= today.AddDays(30))
                     .ToList();
        }

        // === FILTER CELEBRATIONS ===
        public List<EmployeeDetails> FilterCelebrations(string department, string location)
        {
            return _db.EmployeeDetails
                     .Where(e => e.Department == department || e.Location == location)
                     .ToList();
        }

        // === MONTHLY REPORT ===
        public List<object> GetMonthlyReport()
        {
            var today = DateTime.Today;
            var month = today.Month;

            var employees = _db.EmployeeDetails
                .Where(e => e.Status == "Approved")
                .Select(e => new
                {
                    e.EmpId,
                    e.Name,
                    e.Department,
                    DateOfBirth = e.DateOfBirth,   // 👈 keep as DateTime
                    DateOfJoining = e.DateOfJoining
                })
                .ToList();

            var report = new List<object>();

            foreach (var emp in employees)
            {
                if (emp.DateOfBirth.Month == month)
                {
                    report.Add(new
                    {
                        emp.EmpId,
                        emp.Name,
                        emp.Department,
                        Occasion = "Birthday",
                        Date = emp.DateOfBirth.ToString("yyyy-MM-dd") // 👈 Proper ISO format
                    });
                }

                if (emp.DateOfJoining.Month == month)
                {
                    report.Add(new
                    {
                        emp.EmpId,
                        emp.Name,
                        emp.Department,
                        Occasion = "Work Anniversary",
                        Date = emp.DateOfJoining.ToString("yyyy-MM-dd")
                    });
                }
            }

            return report;
        }
 
 
        public List<EmployeeDto> GetAllEmployees()
        {
            return _db.Employees
                .Select(e => new EmployeeDto
                {
                    EmpId = e.EmpId,
                    EmpName = e.EmpName,
                    Username = e.Username,
                    Email = e.Email,
                    IsActive = e.IsActive
                }).ToList();
        }

        public List<EmployeeDetails> GetApprovedEmployees(string? department = null)
        {
            var query = _db.EmployeeDetails
                           .Where(e => e.IsVerifiedByHR == true && e.Status == "Approved");

            if (!string.IsNullOrEmpty(department))
                query = query.Where(e => e.Department == department);

            return query.ToList();
        }

        public List<EmployeeDetails> GetActiveEmployees(string? department = null)
        {
            var query = _db.Employees
                           .Where(e => e.IsActive == true)
                           .Join(_db.EmployeeDetails,
                                 emp => emp.EmpId,
                                 details => details.EmpId,
                                 (emp, details) => new EmployeeDetails
                                 {
                                     EmpId = emp.EmpId,
                                     Name = details.Name,
                                     Department = details.Department,
                                     Email = emp.Email,
                                     Location = details.Location,
                                     DateOfJoining = details.DateOfJoining,
                                     DateOfBirth = details.DateOfBirth,
                                     Status = details.Status
                                 });

            if (!string.IsNullOrEmpty(department))
                query = query.Where(e => e.Department == department);

            return query.ToList();
        }
    }
}
