using Bank_Management_System.BusinessLogic.Managers.Interfaces;
using Bank_Management_System.Core.Enums;
using Bank_Management_System.Core.Models;
using Bank_Management_System.Core.Models.Interfaces;
using Bank_Management_System.Security.Models;

namespace Bank_Management_System.BusinessLogic.Managers.Implementation
{
    public class TransactionManager : ITransactionManager
    {
        private readonly ILoader<Account> _accountLoader;
        private readonly ITransactionLogger _transactionLogger;

        public TransactionManager(
            ILoader<Account> accountLoader,
            ITransactionLogger transactionLogger)
        {
            ArgumentNullException.ThrowIfNull(accountLoader);
            ArgumentNullException.ThrowIfNull(transactionLogger);

            _accountLoader = accountLoader;
            _transactionLogger = transactionLogger;
        }

        public TransactionResult Deposit(Session session, string accountId, decimal amount)
        {
            if (!IsAuthorized(session, accountId, EmployeePermission.Deposit))
                return new PermissionDenied(EmployeePermission.Deposit);

            if (string.IsNullOrWhiteSpace(accountId))
                return new AccountNotFound(string.Empty);

            var account = _accountLoader.GetById(accountId);
            if (account is null)
                return new AccountNotFound(accountId);

            var transaction = new Deposit(amount, session.CurrentUser, account);
            var (updated, result) = Account.Deposit(account, amount);

            if (updated is not null)
                _accountLoader.Update(updated);

            return LogAndReturn(transaction, result);
        }

        public TransactionResult Withdraw(Session session, string accountId, decimal amount)
        {
            if (!IsAuthorized(session, accountId, EmployeePermission.Withdraw))
                return new PermissionDenied(EmployeePermission.Withdraw);

            if (string.IsNullOrWhiteSpace(accountId))
                return new AccountNotFound(string.Empty);

            var account = _accountLoader.GetById(accountId);
            if (account is null)
                return new AccountNotFound(accountId);

            var transaction = new Withdraw(amount, session.CurrentUser, account);
            var (updated, result) = Account.Withdraw(account, amount);

            if (updated is not null)
                _accountLoader.Update(updated);

            return LogAndReturn(transaction, result);
        }

        public TransactionResult Transfer(Session session, string accountId, decimal amount, string targetAccountId)
        {
            if (!IsAuthorized(session, accountId, EmployeePermission.Transfer))
                return new PermissionDenied(EmployeePermission.Transfer);

            if (string.IsNullOrWhiteSpace(accountId))
                return new AccountNotFound(string.Empty);

            var source = _accountLoader.GetById(accountId);
            if (source is null)
                return new AccountNotFound(accountId);

            if (string.IsNullOrWhiteSpace(targetAccountId))
                return new AccountNotFound(string.Empty);

            var target = _accountLoader.GetById(targetAccountId);
            if (target is null)
                return new AccountNotFound(targetAccountId);

            var transaction = new Transfer(amount, session.CurrentUser, source, target);

            if (source.Id == target.Id)
                return LogAndReturn(transaction, new SameAccountTransfer(source.Id));

            if (amount <= 0)
                return LogAndReturn(transaction, new InvalidAmount(amount));

            if (source.IsFrozen)
                return LogAndReturn(transaction, new FrozenAccount(source.Id));

            if (target.IsFrozen)
                return LogAndReturn(transaction, new FrozenAccount(target.Id));

            var (updatedSource, withdrawResult) = Account.Withdraw(source, amount);
            if (updatedSource is null)
                return LogAndReturn(transaction, withdrawResult);

            var (updatedTarget, depositResult) = Account.Deposit(target, amount);
            if (updatedTarget is null)
                return LogAndReturn(transaction, depositResult);

            _accountLoader.Update(updatedSource);
            _accountLoader.Update(updatedTarget);

            return LogAndReturn(transaction, new TransactionSuccess(updatedSource.Balance, updatedTarget.Balance));
        }

        public IReadOnlyList<TransactionLogEntry> GetHistoryFor(string accountId)
        {
            if (string.IsNullOrWhiteSpace(accountId))
                return Array.Empty<TransactionLogEntry>();

            return _transactionLogger.ReadByAccount(accountId);
        }

        public IReadOnlyList<TransactionLogEntry> GetHistoryBy(string personId)
        {
            if (string.IsNullOrWhiteSpace(personId))
                return Array.Empty<TransactionLogEntry>();

            return _transactionLogger.ReadByPerson(personId);
        }

        private TransactionResult LogAndReturn(Transaction transaction, TransactionResult result)
        {
            _transactionLogger.Log(new TransactionLogEntry(transaction, result));
            return result;
        }

        private static bool IsAuthorized(Session? session, string accountId, EmployeePermission required)
        {
            if (session is null || !session.IsActive)
                return false;

            if (session.CurrentUser is Employee emp)
                return (emp.Permissions & required) == required;

            if (session.CurrentUser is Customer)
                return session.ActiveAccount is not null && session.ActiveAccount.Id == accountId;

            return false;
        }
    }
}