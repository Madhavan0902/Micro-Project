using CelebrationPortal.API.DTOs;

using CelebrationPortal.API.Models;

public interface IHrService

{

    bool Login(HrLoginRequest req);

    List<EmployeeDetails> GetPendingApprovals();

    Task<bool> ApproveOrRejectAsync(HrApprovalRequest req);

    Task<List<GreetingTemplate>> GetTemplatesAsync();

    Task<GreetingTemplate?> AddTemplateAsync(GreetingTemplate template);

    Task<GreetingTemplate?> UpdateTemplateAsync(int id, GreetingTemplate template);

    Task<bool> DeleteTemplateAsync(int id);

    Task<bool> SendGreetingAsync(SendGreetingRequest req);

    List<EmployeeDetails> GetUpcomingCelebrations();

    List<EmployeeDetails> FilterCelebrations(string department, string location);
    List<object> GetMonthlyReport();
    // IHrService.cs
    List<EmployeeDto> GetAllEmployees();
    List<EmployeeDetails> GetApprovedEmployees(string? department = null);
    List<EmployeeDetails> GetActiveEmployees(string? department = null);


}
 