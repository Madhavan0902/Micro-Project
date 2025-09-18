using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CelebrationPortal.API.Services;
using CelebrationPortal.API.Helpers;
using CelebrationPortal.API.Models;
using CelebrationPortal.API.Data;
using CelebrationPortal.API.DTOs;
 
namespace CelebrationPortal.API.Controllers
{
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;
        private readonly JwtHelper _jwtHelper;
        private readonly CelebrationDbContext _db;   
 
        public AdminController(IAdminService adminService, JwtHelper jwtHelper, CelebrationDbContext db)
        {
            _adminService = adminService;
            _jwtHelper = jwtHelper;
            _db = db;   
        }

        /// <summary>
        /// Admin login endpoint
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [HttpPost("login")]
        public IActionResult Login([FromBody] AdminLoginRequest req)
        {
            var success = _adminService.Login(req);
            if (!success) return Unauthorized("Invalid Admin credentials");
 
            // save login log
            _db.LoginLogs.Add(new LoginLog
            {
                EmpId = "AD001",
                Username = "admin",
                Role = "Admin",
                LoginTime = DateTime.Now
            });
            _db.SaveChanges();
 
            var token = _jwtHelper.GenerateToken("admin", "Admin", "ADMIN");
 
            return Ok(new
            {
                message = "Admin login successful",
                token,
                user = new { empId = "ADMIN", username = "admin", role = "Admin" }
            });
        }
 
        /// <summary>
        /// Add a new employee
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [Authorize(Roles = "Admin")]
        [HttpPost("add-employee")]
        public async Task<IActionResult> AddEmployee([FromBody] CreateEmployeeRequest req)
        {
            var result = await _adminService.AddEmployeeAsync(req);
            return result ? Ok("Employee added and OTP sent") : BadRequest("Employee already exists");
        }
 
        [Authorize(Roles = "Admin")]
        [HttpGet("employees")]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _adminService.GetAllEmployeesAsync();
            return Ok(employees);
        }
 
        /// <summary>
        /// Activate an employee
        /// </summary>
        /// <param name="empId"></param>
        /// <returns></returns>
        [Authorize(Roles = "Admin")]
        [HttpPut("activate/{empId}")]
        public async Task<IActionResult> Activate(string empId)
        {
            var result = await _adminService.SetEmployeeStatusAsync(empId, true);
            return result ? Ok("Employee activated") : NotFound("Employee not found");
        }
 
        /// <summary>
        /// Deactivate an employee
        /// </summary>
        /// <param name="empId"></param>
        /// <returns></returns>
        [Authorize(Roles = "Admin")]
        [HttpPut("deactivate/{empId}")]
        public async Task<IActionResult> Deactivate(string empId)
        {
            var result = await _adminService.SetEmployeeStatusAsync(empId, false);
            return result ? Ok("Employee deactivated") : NotFound("Employee not found");
        }
 
        /// <summary>
        /// Get all employee details
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "Admin")]
        [HttpGet("login-logs")]
        public IActionResult GetLoginLogs()
        {
            var logs = _adminService.GetLoginLogs();
            return Ok(logs);
        }

        /// <summary>
        /// Get all user activities
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "Admin")]
        [HttpGet("activities")]
        public IActionResult GetUserActivities()
        {
            var activities = _adminService.GetUserActivities();
            return Ok(activities);
        }
    }
}
 