using CelebrationPortal.API.DTOs;
using CelebrationPortal.API.Models;

public interface IEmployeeService
{
    Task<Employee?> ValidateUserAsync(string username, string password);
    Task<bool> VerifyOtpAsync(OtpVerifyRequest request);
    Task<bool> SetPasswordAsync(SetPasswordRequest request);
    Task<bool> SubmitDetailsAsync(string empId, EmployeeDetailsDto request);

    EmployeeDetails? GetProfile(string username);
    EmployeeDetails? GetProfileByEmpId(string empId);

    Task<bool> UpdateDetailsAsync(string empId, EmployeeDetailsDto request);

    List<CelebrationDto> GetTodayCelebrations();
    List<CelebrationDto> GetUpcomingCelebrations();
    List<EmployeeDetails> GetEmployeesByDepartment(string department);
}
