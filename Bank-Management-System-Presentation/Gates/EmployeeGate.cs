using Bank_Management_System.BusinessLogic.Managers.Interfaces;
using Bank_Management_System.Presentation.Screens.Employee;
using Bank_Management_System.Presentation.Screens.Shared;
using Bank_Management_System.Security.Models;

namespace Bank_Management_System.Presentation.Gates
{
    public class EmployeeGate : Gate
    {
        private readonly Session _session;
        private readonly IAccountManager _accountManager;
        private readonly ICustomerManager _customerManager;
        private readonly IEmployeeManager _employeeManager;
        private readonly ITransactionManager _transactionManager;

        public EmployeeGate(
            Session session,
            IAccountManager accountManager,
            ICustomerManager customerManager,
            IEmployeeManager employeeManager,
            ITransactionManager transactionManager)
        {
            _session = session;
            _accountManager = accountManager;
            _customerManager = customerManager;
            _employeeManager = employeeManager;
            _transactionManager = transactionManager;
        }

        protected override string Title 
        { 
            get 
            { 
                return "Employee Menu"; 
            } 
        }

        protected override void DisplayOptions()
        {
            Console.WriteLine("1. Customer Management");
            Console.WriteLine("2. Account Management");
            Console.WriteLine("3. Deposit");
            Console.WriteLine("4. Withdraw");
            Console.WriteLine("5. Transfer");
            Console.WriteLine("6. Transaction History");
            Console.WriteLine("7. Employee Management");
            Console.WriteLine("8. Logout");
        }

        protected override bool HandleOption(int selection)
        {
            switch (selection)
            {
                case 1:
                    new CustomerManagementScreen(_session, _customerManager).Show();
                    break;
                case 2:
                    new AccountManagementScreen(_session, _accountManager).Show();
                    break;
                case 3:
                    new DepositScreen(_session, _transactionManager, _accountManager).Show();
                    break;
                case 4:
                    new WithdrawScreen(_session, _transactionManager, _accountManager).Show();
                    break;
                case 5:
                    new TransferScreen(_session, _transactionManager).Show();
                    break;
                case 6:
                    new TransactionHistoryScreen(_session, _transactionManager).Show();
                    break;
                case 7:
                    new EmployeeManagementScreen(_session, _employeeManager).Show();
                    break;
                case 8:
                    return false;
                default:
                    ShowInvalidSelection();
                    break;
            }

            return true;
        }
    }
}
