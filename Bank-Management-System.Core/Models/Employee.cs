using Bank_Management_System.Core.Enums;

namespace Bank_Management_System.Core.Models
{
    public class Employee : Person
    {
        public string UserName { get; }
        public string Password { get; }
        public EmployeePermission Permissions { get; }

        public Employee(string name, string id, string? phone, string? email,
                string userName, string password, EmployeePermission permissions) : base(name, id, phone, email)
        {
            UserName = userName;
            Password = password;
            Permissions = permissions;
        }

        public static bool Has(Employee employee, EmployeePermission required)
        {
            return employee.Permissions.HasFlag(required);
        }

        public bool Has(EmployeePermission required)
        {
            return Has(this, required);
        }
    }
}
