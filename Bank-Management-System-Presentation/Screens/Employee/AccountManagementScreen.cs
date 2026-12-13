using Bank_Management_System.BusinessLogic.Managers.Interfaces;
using Bank_Management_System.Core.Models;
using Bank_Management_System.Presentation.Screens.Base;
using Bank_Management_System.Security.Models;

namespace Bank_Management_System.Presentation.Screens.Employee
{
    public class AccountManagementScreen : Screen
    {
        private readonly Session _session;
        private readonly IAccountManager _accountManager;

        public AccountManagementScreen(Session session, IAccountManager accountManager) : base("Account Management")
        {
            _session = session;
            _accountManager = accountManager;
        }

        public override void Show()
        {
            RenderHeader();
            Console.WriteLine("1. Open account");
            Console.WriteLine("2. Freeze account");
            Console.WriteLine("3. Unfreeze account");
            Console.WriteLine("4. Delete account");
            Console.WriteLine("5. Get account");
            Console.WriteLine("6. Get accounts of customer");
            string choice = Read("Select an operation");

            switch (choice)
            {
                case "1": OpenAccount(); break;
                case "2": ChangeFreezeState(true); break;
                case "3": ChangeFreezeState(false); break;
                case "4": DeleteAccount(); break;
                case "5": GetAccount(); break;
                case "6": GetAccountsOf(); break;
                default: ShowError("Invalid input."); break;
            }
            Pause();
        }

        private void OpenAccount()
        {
            string customerId = Read("Customer ID");
            string pin = Read("PIN");
            try
            {
                var result = _accountManager.OpenAccount(_session, customerId, pin);
                ShowResult(result.IsSuccess, result.Code);
                if (result.Value is not null)
                    ShowAccount(result.Value);
            }
            catch (FormatException)
            {
                ShowError("The input contains a character that cannot be stored. Please remove the '|' character and try again.");
            }
        }

        private void ChangeFreezeState(bool freeze)
        {
            string id = Read("Account ID");
            var result = freeze
                ? _accountManager.Freeze(_session, id)
                : _accountManager.Unfreeze(_session, id);
            ShowResult(result.IsSuccess, result.Code);
        }

        private void DeleteAccount()
        {
            string id = Read("Account ID");
            var result = _accountManager.DeleteAccount(_session, id);
            ShowResult(result.IsSuccess, result.Code);
        }

        private void GetAccount()
        {
            string id = Read("Account ID");
            Account? account = _accountManager.GetAccount(id);
            if (account is null)
                ShowError("Account not found.");
            else
                ShowAccount(account);
        }

        private void GetAccountsOf()
        {
            string customerId = Read("Customer ID");
            IReadOnlyList<Account> accounts = _accountManager.GetAccountsOf(customerId);
            if (accounts.Count == 0)
                Console.WriteLine("No accounts found.");
            foreach (Account account in accounts)
                ShowAccount(account);
        }

        private static void ShowAccount(Account account)
        {
            Console.WriteLine($"Account: {account.Id} | Owner: {account.OwnerId} | Balance: {account.Balance:C} | Status: {(account.IsFrozen ? "Frozen" : "Active")}");
        }
    }
}
