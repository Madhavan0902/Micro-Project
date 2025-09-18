using Microsoft.AspNetCore.Mvc;
using CelebrationPortal.API.Services;
using CelebrationPortal.API.DTOs;
using CelebrationPortal.API.Helpers;

namespace CelebrationPortal.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAdminService _adminService;
        private readonly IHrService _hrService;
        private readonly IEmployeeService _employeeService;
        private readonly JwtHelper _jwtHelper;

        public AuthController(
            IAdminService adminService,
            IHrService hrService,
            IEmployeeService employeeService,
            JwtHelper jwtHelper)
        {
            _adminService = adminService;
            _hrService = hrService;
            _employeeService = employeeService;
            _jwtHelper = jwtHelper;
        }

        /// <summary>
        /// User login endpoint
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            // === ADMIN LOGIN ===
            if (_adminService.Login(new AdminLoginRequest { Username = req.Username, Password = req.Password }))
            {
                var token = _jwtHelper.GenerateToken(req.Username, "Admin", "ADMIN");
                return Ok(new
                {
                    message = "Admin login successful",
                    token,
                    user = new { empId = "ADMIN", username = req.Username, role = "Admin" }
                });
            }

            // === HR LOGIN ===
            if (_hrService.Login(new HrLoginRequest { Username = req.Username, Password = req.Password }))
            {
                var token = _jwtHelper.GenerateToken(req.Username, "HR", "HR001");
                return Ok(new
                {
                    message = "HR login successful",
                    token,
                    user = new { empId = "HR001", username = req.Username, role = "HR" }
                });
            }

            // === EMPLOYEE LOGIN ===
            var emp = await _employeeService.ValidateUserAsync(req.Username, req.Password);
            if (emp != null)
            {
                var token = _jwtHelper.GenerateToken(emp.Username, "Employee", emp.EmpId);
                return Ok(new
                {
                    message = "Employee login successful",
                    token,
                    user = new { empId = emp.EmpId, username = emp.Username, role = "Employee" }
                });
            }

            // === INVALID LOGIN ===
            return Unauthorized("Invalid username or password");
        }
    }
}
