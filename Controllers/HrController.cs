using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using CelebrationPortal.API.Services;
using CelebrationPortal.API.Helpers;
using CelebrationPortal.API.DTOs;
using CelebrationPortal.API.Models;

namespace CelebrationPortal.API.Controllers
{
    [ApiController]
    [Route("api/hr")]
    public class HrController : ControllerBase
    {
        private readonly IHrService _hrService;
        private readonly JwtHelper _jwtHelper;

        public HrController(IHrService hrService, JwtHelper jwtHelper)
        {
            _hrService = hrService;
            _jwtHelper = jwtHelper;
        }

        // === LOGIN ===
        [HttpPost("login")]
        public IActionResult Login([FromBody] HrLoginRequest req)
        {
            var success = _hrService.Login(req);
            if (!success) return Unauthorized("Invalid HR credentials");

            var token = _jwtHelper.GenerateToken("hradmin", "HR", "HR001");

            return Ok(new
            {
                message = "HR login successful",
                token,
                user = new { empId = "HR001", username = "hradmin", role = "HR" }
            });
        }

        // === PENDING APPROVALS ===
        [Authorize(Roles = "HR")]
        [HttpGet("pending")]
        public IActionResult GetPendingApprovals()
        {
            var list = _hrService.GetPendingApprovals();
            return Ok(list);
        }

        // ✅ ADD THIS → APPROVE / REJECT
        [Authorize(Roles = "HR")]
        [HttpPost("approve-reject")]
        public async Task<IActionResult> ApproveOrReject([FromBody] HrApprovalRequest req)
        {
            var result = await _hrService.ApproveOrRejectAsync(req);
            return result ? Ok($"Employee {req.EmpId} {req.Action}") : NotFound("Employee not found");
        }

        // === EMPLOYEES ===
        [Authorize(Roles = "HR")]
        [HttpGet("employees")]
        public IActionResult GetAllEmployeesForHR()
        {
            var employees = _hrService.GetAllEmployees();
            return Ok(employees);
        }

        [Authorize(Roles = "HR")]
        [HttpGet("employees/active")]
        public IActionResult GetActiveEmployees()
        {
            var employees = _hrService.GetActiveEmployees();
            return Ok(employees);
        }

        [Authorize(Roles = "HR")]
        [HttpGet("employees/approved")]
        public IActionResult GetApprovedEmployees([FromQuery] string? department)
        {
            var employees = _hrService.GetApprovedEmployees(department);
            return Ok(employees);
        }

        // === TEMPLATE MGMT ===
        [Authorize(Roles = "HR")]
        [HttpGet("templates")]
        public async Task<IActionResult> GetTemplates()
        {
            var list = await _hrService.GetTemplatesAsync();
            return Ok(list);
        }

        [Authorize(Roles = "HR")]
        [HttpPost("templates")]
        public async Task<IActionResult> AddTemplate([FromBody] GreetingTemplate template)
        {
            var result = await _hrService.AddTemplateAsync(template);
            return Ok(result);
        }

        [Authorize(Roles = "HR")]
        [HttpPut("templates/{id}")]
        public async Task<IActionResult> UpdateTemplate(int id, [FromBody] GreetingTemplate template)
        {
            var result = await _hrService.UpdateTemplateAsync(id, template);
            return result != null ? Ok(result) : NotFound("Template not found");
        }

        [Authorize(Roles = "HR")]
        [HttpDelete("templates/{id}")]
        public async Task<IActionResult> DeleteTemplate(int id)
        {
            var result = await _hrService.DeleteTemplateAsync(id);
            return result ? Ok("Template deleted") : NotFound("Template not found");
        }

        // === SEND GREETING ===
        [Authorize(Roles = "HR")]
        [HttpPost("send-greeting")]
        public async Task<IActionResult> SendGreeting([FromBody] SendGreetingRequest req)
        {
            var result = await _hrService.SendGreetingAsync(req);
            return result ? Ok("Greeting sent") : BadRequest("Error sending greeting");
        }

        // === REPORTS ===
        [Authorize(Roles = "HR")]
        [HttpGet("upcoming-celebrations")]
        public IActionResult GetUpcomingCelebrations()
        {
            var list = _hrService.GetUpcomingCelebrations();
            return Ok(list);
        }

        [Authorize(Roles = "HR")]
        [HttpGet("filter")]
        public IActionResult FilterCelebrations([FromQuery] string department, [FromQuery] string location)
        {
            var list = _hrService.FilterCelebrations(department, location);
            return Ok(list);
        }

        [Authorize(Roles = "HR")]
        [HttpGet("reports/monthly")]
        public IActionResult GetMonthlyReport()
        {
            var list = _hrService.GetMonthlyReport();
            return Ok(list);
        }
    }
}
