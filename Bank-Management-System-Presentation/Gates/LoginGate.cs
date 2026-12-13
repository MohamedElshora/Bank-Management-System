using Bank_Management_System.BusinessLogic.Managers.Interfaces;
using Bank_Management_System.Presentation.Screens.Base;
using Bank_Management_System.Security.Managers.Interfaces;
using Bank_Management_System.Security.Models;

namespace Bank_Management_System.Presentation.Gates
{
    public class LoginGate
    {
        private const int MaxCredentialAttempts = 3;
        private readonly IAuthenticator _authenticator;
        private readonly IAccountManager _accountManager;
        private readonly ICustomerManager _customerManager;
        private readonly IEmployeeManager _employeeManager;
        private readonly ITransactionManager _transactionManager;

        public LoginGate(
            IAuthenticator authenticator,
            IAccountManager accountManager,
            ICustomerManager customerManager,
            IEmployeeManager employeeManager,
            ITransactionManager transactionManager)
        {
            _authenticator = authenticator;
            _accountManager = accountManager;
            _customerManager = customerManager;
            _employeeManager = employeeManager;
            _transactionManager = transactionManager;
        }

        public void Run()
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("=== Bank Management System ===");
                Console.WriteLine("1. Employee");
                Console.WriteLine("2. Customer");
                Console.WriteLine("3. Exit");
                Console.Write("Select a role: ");
                string? input = Console.ReadLine();
                string selection = input is null ? string.Empty : input.Trim();

                switch (selection)
                {
                    case "1":
                        LoginEmployee();
                        break;
                    case "2":
                        LoginCustomer();
                        break;
                    case "3":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid selection. Press Enter to continue...");
                        Console.ReadLine();
                        break;
                }
            }
        }

        private void LoginEmployee()
        {
            for (int attempt = 1; attempt <= MaxCredentialAttempts; attempt++)
            {
                Console.Clear();
                Console.WriteLine($"=== Employee Login ({attempt}/{MaxCredentialAttempts}) ===");
                string userName = Read("Username");
                string password = Read("Password");

                try
                {
                    var result = _authenticator.LoginEmployee(userName, password);
                    if (result.IsSuccess)
                    {
                        new EmployeeGate(result.Value, _accountManager, _customerManager, _employeeManager, _transactionManager).Run();
                        Logout(result.Value);
                        return;
                    }

                    ShowError($"Login failed: {result.Code}.");
                }
                catch (FormatException)
                {
                    ShowError("The input contains a character that cannot be stored. Please remove the '|' character and try again.");
                }

                if (attempt < MaxCredentialAttempts)
                    ContinuePrompt();
            }

            Console.WriteLine("Login locked after three failed attempts. Press Enter to return to role selection...");
            Console.ReadLine();
        }

        private void LoginCustomer()
        {
            for (int attempt = 1; attempt <= MaxCredentialAttempts; attempt++)
            {
                Console.Clear();
                Console.WriteLine($"=== Customer Login ({attempt}/{MaxCredentialAttempts}) ===");
                string accountId = Read("Account ID");
                string pin = Read("PIN");

                try
                {
                    var result = _authenticator.LoginCustomer(accountId, pin);
                    if (result.IsSuccess)
                    {
                        new CustomerGate(result.Value, _accountManager, _transactionManager).Run();
                        Logout(result.Value);
                        return;
                    }

                    ShowError($"Login failed: {result.Code}.");
                }
                catch (FormatException)
                {
                    ShowError("The input contains a character that cannot be stored. Please remove the '|' character and try again.");
                }

                if (attempt < MaxCredentialAttempts)
                    ContinuePrompt();
            }

            Console.WriteLine("Login locked after three failed attempts. Press Enter to return to role selection...");
            Console.ReadLine();
        }

        private void Logout(Session session)
        {
            _authenticator.Logout(session);
        }

        private static string Read(string prompt)
        {
            Console.Write($"{prompt}: ");
            string? input = Console.ReadLine();
            return input is null ? string.Empty : input.Trim();
        }

        private static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        private static void ContinuePrompt()
        {
            Console.WriteLine("Press Enter to try again...");
            Console.ReadLine();
        }
    }
}
