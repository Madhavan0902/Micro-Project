using CelebrationPortal.API.DTOs;

using CelebrationPortal.API.Models;

public interface IAdminService

{

    bool Login(AdminLoginRequest req);


    Task<bool> AddEmployeeAsync(CreateEmployeeRequest req);

    Task<bool> SetEmployeeStatusAsync(string empId, bool isActive);

    List<LoginLog> GetLoginLogs();

    List<UserActivity> GetUserActivities();

    Task<List<EmployeeDto>> GetAllEmployeesAsync();


}
 