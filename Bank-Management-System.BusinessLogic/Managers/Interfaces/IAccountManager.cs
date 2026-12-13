using Bank_Management_System.BusinessLogic.Models;
using Bank_Management_System.Core.Models;
using Bank_Management_System.Core.Models.Interfaces;
using Bank_Management_System.Security.Models;

namespace Bank_Management_System.BusinessLogic.Managers.Interfaces
{
    public interface IAccountManager
    {
        Account? GetAccount(string accountId);
        IReadOnlyList<Account> GetAccountsOf(string customerId);
        AccountResult OpenAccount(Session session, string customerId, string pin);
        AccountResult Freeze(Session session, string accountId);
        AccountResult Unfreeze(Session session, string accountId);
        AccountResult DeleteAccount(Session session, string accountId);
    }
}
