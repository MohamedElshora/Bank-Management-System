using Bank_Management_System.BusinessLogic.Managers.Interfaces;
using Bank_Management_System.Core.Models;
using Bank_Management_System.Presentation.Screens.Base;
using Bank_Management_System.Security.Models;

namespace Bank_Management_System.Presentation.Screens.Shared
{
    public class TransferScreen : Screen
    {
        private readonly Session _session;
        private readonly ITransactionManager _transactionManager;

        public TransferScreen(Session session, ITransactionManager transactionManager) : base("Transfer")
        {
            _session = session;
            _transactionManager = transactionManager;
        }

        public override void Show()
        {
            RenderHeader();
            string sourceId;
            if (_session.ActiveAccount is null)
                sourceId = Read("Source account ID");
            else
                sourceId = _session.ActiveAccount.Id;
            string targetId = Read("Target account ID");
            if (TryReadDecimal("Amount", out decimal amount))
            {
                try
                {
                    TransactionResult result = _transactionManager.Transfer(_session, sourceId, amount, targetId);
                    ShowResult(result.IsSuccessful, result.Code);
                }
                catch (FormatException)
                {
                    ShowError("The input contains a character that cannot be stored. Please remove the '|' character and try again.");
                }
            }
            Pause();
        }
    }
}
