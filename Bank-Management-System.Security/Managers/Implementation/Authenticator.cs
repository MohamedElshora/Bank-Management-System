using Bank_Management_System.Core.Models;
using Bank_Management_System.Core.Models.Interfaces;
using Bank_Management_System.Security.Enums;
using Bank_Management_System.Security.Managers.Interfaces;
using Bank_Management_System.Security.Models;

namespace Bank_Management_System.Security.Managers.Implementation
{
    public class Authenticator : IAuthenticator
    {
        private readonly IEmployeeLoader _employeeLoader;
        private readonly ILoader<Account> _accountLoader;
        private readonly ILoader<Customer> _customerLoader;
        private readonly ILogger<LoginLogEntry> _loginLogger;

        public Authenticator(
            IEmployeeLoader employeeLoader,
            ILoader<Account> accountLoader,
            ILoader<Customer> customerLoader,
            ILogger<LoginLogEntry> loginLogger)
        {
            ArgumentNullException.ThrowIfNull(employeeLoader);
            ArgumentNullException.ThrowIfNull(accountLoader);
            ArgumentNullException.ThrowIfNull(customerLoader);
            ArgumentNullException.ThrowIfNull(loginLogger);

            _employeeLoader = employeeLoader;
            _accountLoader = accountLoader;
            _customerLoader = customerLoader;
            _loginLogger = loginLogger;
        }

        public AuthResult LoginEmployee(string userName, string password)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
                return AuthResult.Fail(AuthErrorCode.InvalidInput);

            string trimmedUserName = userName.Trim();
            var employee = _employeeLoader.GetByUserName(trimmedUserName);

            if (employee is null)
            {
                _loginLogger.Log(new LoginLogEntry(DateTime.UtcNow, trimmedUserName, null, false));
                return AuthResult.Fail(AuthErrorCode.NotFound);
            }

            if (employee.Password != password)
            {
                _loginLogger.Log(new LoginLogEntry(employee, false));
                return AuthResult.Fail(AuthErrorCode.Unauthorized);
            }

            _loginLogger.Log(new LoginLogEntry(employee, true));
            return AuthResult.Ok(new Session(employee, null));
        }

        public AuthResult LoginCustomer(string accountId, string pin)
        {
            if (string.IsNullOrWhiteSpace(accountId) || string.IsNullOrWhiteSpace(pin))
                return AuthResult.Fail(AuthErrorCode.InvalidInput);

            string trimmedAccountId = accountId.Trim();
            var account = _accountLoader.GetById(trimmedAccountId);

            if (account is null)
            {
                _loginLogger.Log(new LoginLogEntry(DateTime.UtcNow, trimmedAccountId, "Customer", false));

                return AuthResult.Fail(AuthErrorCode.NotFound);
            }

            var customer = _customerLoader.GetById(account.OwnerId);
            if (customer is null)
                return AuthResult.Fail(AuthErrorCode.NotFound);

            if (account.Pin != pin.Trim())
            {
                _loginLogger.Log(new LoginLogEntry(customer, false));
                return AuthResult.Fail(AuthErrorCode.Unauthorized);
            }

            _loginLogger.Log(new LoginLogEntry(customer, true));
            return AuthResult.Ok(new Session(customer, account));
        }

        public void Logout(Session session)
        {
            if (session is null)
                throw new ArgumentNullException(nameof(session));

            session.Clear();
        }
    }
}