using Bank_Management_System.Core.Enums;
using Bank_Management_System.Core.Models;
using Bank_Management_System.Security.Models;

namespace Bank_Management_System.BusinessLogic.Managers.Implementation
{
    internal static class ManagerHelpers
    {
        internal static bool NotAuthorized(Session? session, EmployeePermission permission)
        {
            return session is null || !session.IsActive || session.CurrentUser is not Employee employee || !Employee.Has(employee, permission);
        }

        internal static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

    }
}
