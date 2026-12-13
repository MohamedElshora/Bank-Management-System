using Bank_Management_System.BusinessLogic.Managers.Interfaces;
using Bank_Management_System.Core.Enums;
using EmployeeModel = Bank_Management_System.Core.Models.Employee;
using Bank_Management_System.Presentation.Screens.Base;
using Bank_Management_System.Security.Models;

namespace Bank_Management_System.Presentation.Screens.Employee
{
    public class EmployeeManagementScreen : Screen
    {
        private readonly Session _session;
        private readonly IEmployeeManager _employeeManager;

        public EmployeeManagementScreen(Session session, IEmployeeManager employeeManager) : base("Employee Management")
        {
            _session = session;
            _employeeManager = employeeManager;
        }

        public override void Show()
        {
            RenderHeader();
            Console.WriteLine("1. Create employee");
            Console.WriteLine("2. Update employee");
            Console.WriteLine("3. Delete employee");
            Console.WriteLine("4. Get employee by ID");
            Console.WriteLine("5. Get employee by username");
            Console.WriteLine("6. Get all employees");
            string choice = Read("Select an operation");

            switch (choice)
            {
                case "1": CreateEmployee(); break;
                case "2": UpdateEmployee(); break;
                case "3": DeleteEmployee(); break;
                case "4": GetEmployee(); break;
                case "5": GetByUserName(); break;
                case "6": GetAllEmployees(); break;
                default: ShowError("Invalid input."); break;
            }
            Pause();
        }

        private void CreateEmployee()
        {
            string name = Read("Name");
            string? phone = ReadOptional("Phone (optional)");
            string? email = ReadOptional("Email (optional)");
            string userName = Read("Username");
            string password = Read("Password");
            if (!TryReadPermissions(out EmployeePermission permissions))
                return;

            try
            {
                var result = _employeeManager.CreateEmployee(_session, name, phone, email, userName, password, permissions);
                ShowResult(result.IsSuccess, result.Code);
                if (result.Value is not null)
                    ShowEmployee(result.Value);
            }
            catch (FormatException)
            {
                ShowError("The input contains a character that cannot be stored. Please remove the '|' character and try again.");
            }
        }

        private void UpdateEmployee()
        {
            string id = Read("Employee ID");
            string? phone = ReadOptional("New phone (blank to clear)");
            string? email = ReadOptional("New email (blank to clear)");
            string userName = Read("Username");
            string? password = ReadOptional("New password (blank to keep current)");
            if (!TryReadPermissions(out EmployeePermission permissions))
                return;

            try
            {
                var result = _employeeManager.UpdateEmployee(_session, id, phone, email, userName, password, permissions);
                ShowResult(result.IsSuccess, result.Code);
                if (result.Value is not null)
                    ShowEmployee(result.Value);
            }
            catch (FormatException)
            {
                ShowError("The input contains a character that cannot be stored. Please remove the '|' character and try again.");
            }
        }

        private void DeleteEmployee()
        {
            string id = Read("Employee ID");
            var result = _employeeManager.DeleteEmployee(_session, id);
            ShowResult(result.IsSuccess, result.Code);
        }

        private void GetEmployee()
        {
            string id = Read("Employee ID");
            EmployeeModel? employee = _employeeManager.GetEmployee(id);
            if (employee is null)
                ShowError("Employee not found.");
            else
                ShowEmployee(employee);
        }

        private void GetByUserName()
        {
            string userName = Read("Username");
            EmployeeModel? employee = _employeeManager.GetByUserName(userName);
            if (employee is null)
                ShowError("Employee not found.");
            else
                ShowEmployee(employee);
        }

        private void GetAllEmployees()
        {
            IReadOnlyList<EmployeeModel> employees = _employeeManager.GetAllEmployees();
            if (employees.Count == 0)
                Console.WriteLine("No employees found.");
            foreach (EmployeeModel employee in employees)
                ShowEmployee(employee);
        }

        private bool TryReadPermissions(out EmployeePermission permissions)
        {
            string input = Read("Permissions (e.g. All, AddCustomer, Deposit)");
            if (Enum.TryParse(input, true, out permissions))
                return true;

            ShowError("Unrecognized permissions value.");
            return false;
        }

        private static void ShowEmployee(EmployeeModel employee)
        {
            string phone = employee.Phone is null ? "-" : employee.Phone;
            string email = employee.Email is null ? "-" : employee.Email;
            Console.WriteLine($"ID: {employee.Id} | Name: {employee.Name} | Username: {employee.UserName} | Phone: {phone} | Email: {email} | Permissions: {employee.Permissions}");
        }
    }
}
