using Bank_Management_System.BusinessLogic.Managers.Implementation;
using Bank_Management_System.BusinessLogic.Managers.Interfaces;
using Bank_Management_System.DataAccess.Loaders.Implementation;
using Bank_Management_System.DataAccess.Loggers.Implementation;
using Bank_Management_System.Presentation.Gates;
using Bank_Management_System.Security.Managers.Implementation;
using Bank_Management_System.Security.Managers.Interfaces;

string dataDirectory = Path.Combine(AppContext.BaseDirectory, "Data");
Directory.CreateDirectory(dataDirectory);

var employeeLoader = new EmployeeLoader(Path.Combine(dataDirectory, "Employees.txt"));
var customerLoader = new CustomerLoader(Path.Combine(dataDirectory, "Customers.txt"));
var accountLoader = new AccountLoader(Path.Combine(dataDirectory, "Accounts.txt"));
var transactionLogger = new TransactionLogger(Path.Combine(dataDirectory, "Transactions.txt"));
var loginLogger = new LoginLogger(Path.Combine(dataDirectory, "LoginLogs.txt"));

IAuthenticator authenticator = new Authenticator(employeeLoader, accountLoader, customerLoader, loginLogger);
IEmployeeManager employeeManager = new EmployeeManager(employeeLoader);
ICustomerManager customerManager = new CustomerManager(customerLoader, accountLoader);
IAccountManager accountManager = new AccountManager(accountLoader, customerLoader);
ITransactionManager transactionManager = new TransactionManager(accountLoader, transactionLogger);

new LoginGate(authenticator, accountManager, customerManager, employeeManager, transactionManager).Run();