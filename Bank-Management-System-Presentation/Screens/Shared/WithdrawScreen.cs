using Bank_Management_System.BusinessLogic.Managers.Interfaces;
using Bank_Management_System.Core.Models;
using Bank_Management_System.Presentation.Screens.Base;
using Bank_Management_System.Security.Models;

namespace Bank_Management_System.Presentation.Screens.Shared
{
    public class WithdrawScreen : Screen
    {
        private readonly Session _session;
        private readonly ITransactionManager _transactionManager;
        private readonly IAccountManager _accountManager;

        public WithdrawScreen(Session session, ITransactionManager transactionManager, IAccountManager accountManager) : base("Withdraw")
        {
            _session = session;
            _transactionManager = transactionManager;
            _accountManager = accountManager;
        }

        public override void Show()
        {
            RenderHeader();
            string accountId;
            if (_session.ActiveAccount is null)
                accountId = Read("Account ID");
            else
                accountId = _session.ActiveAccount.Id;

            if (TryReadDecimal("Amount", out decimal amount))
            {
                try
                {
                    TransactionResult result = _transactionManager.Withdraw(_session, accountId, amount);
                    ShowResult(result.IsSuccessful, result.Code);
                    if (result.IsSuccessful)
                        ShowLiveBalance(_accountManager.GetAccount(accountId));
                }
                catch (FormatException)
                {
                    ShowError("The input contains a character that cannot be stored. Please remove the '|' character and try again.");
                }
            }
            Pause();
        }

        private void ShowLiveBalance(Account? account)
        {
            if (account is not null)
                Console.WriteLine($"Current balance: {account.Balance:C}");
        }
    }
}
