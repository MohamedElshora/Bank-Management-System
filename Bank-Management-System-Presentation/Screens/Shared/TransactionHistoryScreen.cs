using Bank_Management_System.BusinessLogic.Managers.Interfaces;
using Bank_Management_System.Core.Models;
using Bank_Management_System.Presentation.Screens.Base;
using Bank_Management_System.Security.Models;

namespace Bank_Management_System.Presentation.Screens.Shared
{
    public class TransactionHistoryScreen : Screen
    {
        private readonly Session _session;
        private readonly ITransactionManager _transactionManager;

        public TransactionHistoryScreen(Session session, ITransactionManager transactionManager) : base("Transaction History")
        {
            _session = session;
            _transactionManager = transactionManager;
        }

        public override void Show()
        {
            RenderHeader();
            if (_session.ActiveAccount is not null)
            {
                DisplayHistory(_transactionManager.GetHistoryFor(_session.ActiveAccount.Id));
            }
            else
            {
                Console.WriteLine("1. By account ID");
                Console.WriteLine("2. By person ID");
                string choice = Read("Select history type");
                string id = Read("ID");
                if (choice == "1")
                    DisplayHistory(_transactionManager.GetHistoryFor(id));
                else if (choice == "2")
                    DisplayHistory(_transactionManager.GetHistoryBy(id));
                else
                    ShowError("Invalid input.");
            }
            Pause();
        }

        private static void DisplayHistory(IReadOnlyList<TransactionLogEntry> entries)
        {
            if (entries.Count == 0)
            {
                Console.WriteLine("No transactions found.");
                return;
            }

            foreach (TransactionLogEntry entry in entries)
            {
                string targetId = entry.TargetId is null ? "-" : entry.TargetId;
                Console.WriteLine($"{entry.TimeStamp:O} | {entry.Type} | Amount: {entry.Amount:C} | Source: {entry.SourceId} | Target: {targetId} | Result: {entry.Code}");
            }
        }
    }
}
