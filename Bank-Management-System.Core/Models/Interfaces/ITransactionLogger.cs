using Bank_Management_System.Core.Models;

namespace Bank_Management_System.Core.Models.Interfaces
{
    public interface ITransactionLogger : ILogger<TransactionLogEntry>
    {
        IReadOnlyList<TransactionLogEntry> ReadByPerson(string personId);
        IReadOnlyList<TransactionLogEntry> ReadByAccount(string accountId);
    }
}
