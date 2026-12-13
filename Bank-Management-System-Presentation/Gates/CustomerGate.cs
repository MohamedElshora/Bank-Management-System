using Bank_Management_System.BusinessLogic.Managers.Interfaces;
using Bank_Management_System.Presentation.Screens.Customer;
using Bank_Management_System.Presentation.Screens.Shared;
using Bank_Management_System.Security.Models;

namespace Bank_Management_System.Presentation.Gates
{
    public class CustomerGate : Gate
    {
        private readonly Session _session;
        private readonly IAccountManager _accountManager;
        private readonly ITransactionManager _transactionManager;

        public CustomerGate(Session session, IAccountManager accountManager, ITransactionManager transactionManager)
        {
            _session = session;
            _accountManager = accountManager;
            _transactionManager = transactionManager;
        }

        protected override string Title 
        { 
            get
            { 
                return "Customer Menu"; 
            }
        }

        protected override void DisplayOptions()
        {
            Console.WriteLine("1. View Account Details / Balance");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. Transfer");
            Console.WriteLine("5. Transaction History");
            Console.WriteLine("6. Logout");
        }

        protected override bool HandleOption(int selection)
        {
            switch (selection)
            {
                case 1:
                    new CustomerAccountDetailsScreen(_session, _accountManager).Show();
                    break;
                case 2:
                    new DepositScreen(_session, _transactionManager, _accountManager).Show();
                    break;
                case 3:
                    new WithdrawScreen(_session, _transactionManager, _accountManager).Show();
                    break;
                case 4:
                    new TransferScreen(_session, _transactionManager).Show();
                    break;
                case 5:
                    new TransactionHistoryScreen(_session, _transactionManager).Show();
                    break;
                case 6:
                    return false;
                default:
                    ShowInvalidSelection();
                    break;
            }

            return true;
        }
    }
}
