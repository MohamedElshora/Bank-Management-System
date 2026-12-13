using Bank_Management_System.BusinessLogic.Models;
using Bank_Management_System.Core.Enums;
using Bank_Management_System.Core.Models;
using Bank_Management_System.Core.Models.Interfaces;
using Bank_Management_System.Security.Models;

namespace Bank_Management_System.BusinessLogic.Managers.Interfaces
{
    public interface IEmployeeManager
    {
        Employee? GetEmployee(string employeeId);
        Employee? GetByUserName(string userName);
        IReadOnlyList<Employee> GetAllEmployees();
        EmployeeResult CreateEmployee(Session session, string name, string? phone, string? email,
                                      string userName, string password, EmployeePermission permissions);
        EmployeeResult UpdateEmployee(Session session, string employeeId, string? phone, string? email,
                                      string userName, string? newPassword, EmployeePermission permissions);
        EmployeeResult DeleteEmployee(Session session, string employeeId);
    }
}
