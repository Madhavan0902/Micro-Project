using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CelebrationPortal.API.DTOs;
using System.Security.Claims;
using CelebrationPortal.API.Helpers;
using CelebrationPortal.API.Services;
using CelebrationPortal.API.Models;
 
namespace CelebrationPortal.API.Controllers
{
    [ApiController]
    [Route("api/employee")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly JwtHelper _jwtHelper;
 
        public EmployeeController(IEmployeeService employeeService, JwtHelper jwtHelper)
        {
            _employeeService = employeeService;
            _jwtHelper = jwtHelper;
        }
 
        /// <summary>
        /// Employee login endpoint
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] EmployeeLoginRequest request)
        {
            var emp = await _employeeService.ValidateUserAsync(request.Username, request.Password);
            if (emp == null) return Unauthorized("Invalid credentials");
 
            var token = _jwtHelper.GenerateToken(emp.Username, "Employee", emp.EmpId);
 
            return Ok(new
            {
                message = "Employee login successful",
                token,
                user = new { empId = emp.EmpId, username = emp.Username, role = "Employee" }
            });
        }
 
        /// <summary>
        /// Request OTP for password reset
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] OtpVerifyRequest request)
        {
            var success = await _employeeService.VerifyOtpAsync(request);
            return success ? Ok("OTP verified") : BadRequest("Invalid OTP");
        }
 
        /// <summary>
        /// Set new password after OTP verification
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("set-password")]
        public async Task<IActionResult> SetPassword([FromBody] SetPasswordRequest request)
        {
            var success = await _employeeService.SetPasswordAsync(request);
            return success ? Ok("Password set") : BadRequest("Mismatch or error");
        }
 
        /// <summary>
        /// Submit employee details for the first time
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Authorize(Roles = "Employee")]
        [HttpPost("submit-details")]
        public async Task<IActionResult> SubmitDetails([FromBody] EmployeeDetailsDto request)
        {
            var empId = User.FindFirstValue("EmpId"); // custom claim
            if (string.IsNullOrEmpty(empId)) return Unauthorized("Invalid token");
 
            var success = await _employeeService.SubmitDetailsAsync(empId, request);
            return success ? Ok("Details submitted") : BadRequest("Already submitted");
        }
 
        /// <summary>
        /// Update employee details
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Authorize(Roles = "Employee")]
        [HttpPut("update-details")]
        public async Task<IActionResult> UpdateDetails([FromBody] EmployeeDetailsDto request)
        {
            var empId = User.FindFirstValue("EmpId");
            if (string.IsNullOrEmpty(empId)) return Unauthorized("Invalid token");
 
            var success = await _employeeService.UpdateDetailsAsync(empId, request);
            return success ? Ok("Details updated") : BadRequest("Error updating details");
        }
 
        /// <summary>
        /// Get employee profile by EmpId
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "Employee")]
        [HttpGet("profile")]
        public IActionResult GetProfile()
        {
            var empId = User.FindFirstValue("EmpId");
            if (string.IsNullOrEmpty(empId)) return Unauthorized("Invalid token");
 
            var profile = _employeeService.GetProfileByEmpId(empId);
            return profile != null ? Ok(profile) : NotFound("Profile not found");
        }
 
        /// <summary>
        /// Get today's celebrations for the employee
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "Employee")]
        [HttpGet("today-celebrations")]
        public IActionResult GetTodayCelebrations()
        {
            var celebrations = _employeeService.GetTodayCelebrations();
            return Ok(celebrations);
        }

        /// <summary>
        /// / Get upcoming celebrations for the employee
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "Employee")]
        [HttpGet("upcoming-celebrations")]
        public IActionResult GetUpcomingCelebrations()
        {
            var celebrations = _employeeService.GetUpcomingCelebrations();
            return Ok(celebrations);
        }

        /// <summary>
        /// Get employees by department
        /// </summary>
        /// <param name="department"></param>
        /// <returns></returns>
        [Authorize(Roles = "Employee")]
        [HttpGet("by-department/{department}")]
        public IActionResult GetByDepartment(string department)
        {
            var employees = _employeeService.GetEmployeesByDepartment(department);
            return Ok(employees);
        }
    }
}
 