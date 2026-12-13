using Bank_Management_System.BusinessLogic.Managers.Interfaces;
using Bank_Management_System.Core.Models;
using Bank_Management_System.Presentation.Screens.Base;
using Bank_Management_System.Security.Models;

namespace Bank_Management_System.Presentation.Screens.Customer
{
    public class CustomerAccountDetailsScreen : Screen
    {
        private readonly Session _session;
        private readonly IAccountManager _accountManager;

        public CustomerAccountDetailsScreen(Session session, IAccountManager accountManager) : base("Account Details")
        {
            _session = session;
            _accountManager = accountManager;
        }

        public override void Show()
        {
            RenderHeader();
            string? accountId = _session.ActiveAccount is not null ? _session.ActiveAccount.Id : null;
            if (string.IsNullOrWhiteSpace(accountId))
            {
                ShowError("There is no active account in this session.");
                Pause();
                return;
            }

            DisplayAccount(_accountManager.GetAccount(accountId));
            Pause();
        }

        private void DisplayAccount(Account? account)
        {
            if (account is null)
            {
                ShowError("Account not found.");
                return;
            }

            Console.WriteLine($"Account ID: {account.Id}");
            Console.WriteLine($"Owner ID: {account.OwnerId}");
            Console.WriteLine($"Balance: {account.Balance:C}");
            Console.WriteLine($"Status: {(account.IsFrozen ? "Frozen" : "Active")}");
        }
    }
}
