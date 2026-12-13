namespace Bank_Management_System.Core.Models
{
    public class Account
    {
        public string Id { get; }
        public string Pin { get; }
        public string OwnerId { get; }
        public decimal Balance { get; }
        public bool IsFrozen { get; }

        public Account(string id, string pin, string ownerId, decimal balance, bool isFrozen)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(id);
            ArgumentException.ThrowIfNullOrWhiteSpace(ownerId);
            ArgumentOutOfRangeException.ThrowIfNegative(balance, nameof(balance));
            Id = id;
            Pin = pin;
            OwnerId = ownerId;
            Balance = balance;
            IsFrozen = isFrozen;
        }

        public Account(string id, string pin, string ownerId) : this(id, pin, ownerId, 0, false)
        {
        }

        public static Account UpdatePin(Account account, string newPin)
        {
            ArgumentNullException.ThrowIfNull(account);
            ArgumentException.ThrowIfNullOrWhiteSpace(newPin);

            return new Account(account.Id, newPin, account.OwnerId, account.Balance, account.IsFrozen);
        }

        public static (Account? Updated, TransactionResult Result) Withdraw(Account account, decimal amount)
        {
            ArgumentNullException.ThrowIfNull(account);
            if (amount <= 0) return (null, new InvalidAmount(amount));
            if (account.IsFrozen) return (null, new FrozenAccount(account.Id));
            if (account.Balance < amount) return (null, new InsufficientFunds(amount, account.Balance));

            var updated = new Account(account.Id, account.Pin, account.OwnerId, account.Balance - amount, account.IsFrozen);
            return (updated, new TransactionSuccess(updated.Balance));
        }

        public static (Account? Updated, TransactionResult Result) Deposit(Account account, decimal amount)
        {
            ArgumentNullException.ThrowIfNull(account);
            if (amount <= 0) return (null, new InvalidAmount(amount));
            if (account.IsFrozen) return (null, new FrozenAccount(account.Id));

            var updated = new Account(account.Id, account.Pin, account.OwnerId, account.Balance + amount, account.IsFrozen);
            return (updated, new TransactionSuccess(updated.Balance));
        }

        public static Account? Freeze(Account account)
        {
            ArgumentNullException.ThrowIfNull(account);
            if (account.IsFrozen) return null;

            return new Account(account.Id, account.Pin, account.OwnerId, account.Balance, true);
        }

        public static Account? Unfreeze(Account account)
        {
            ArgumentNullException.ThrowIfNull(account);
            if (!account.IsFrozen) return null;

            return new Account(account.Id, account.Pin, account.OwnerId, account.Balance, false);
        }
    }
}