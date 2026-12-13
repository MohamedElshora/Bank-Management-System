using Bank_Management_System.Core.Enums;
using Bank_Management_System.Core.Models.Interfaces;

namespace Bank_Management_System.Core.Models
{
    public abstract class Transaction
    {
        public decimal Amount { get; }
        public string CreatorId { get; }
        public string SourceId { get; }
        public abstract TransactionType Type { get; }

        protected Transaction(decimal amount, Person creator, Account from)
        {
            Amount = amount;
            CreatorId = creator.Id;
            SourceId = from.Id;
        }
    }

    public class Deposit : Transaction
    {
        public override TransactionType Type
        {
            get
            {
                return TransactionType.Deposit;
            }
        }

        public Deposit(decimal amount, Person creator, Account to) : base(amount, creator, to)
        {

        }
    }

    public class Withdraw : Transaction
    {
        public override TransactionType Type
        {
            get
            {
                return TransactionType.Withdraw;
            }
        }

        public Withdraw(decimal amount, Person creator, Account from) : base(amount, creator, from)
        {

        }
    }

    public class Transfer : Transaction
    {
        public string TargetId { get; }
        public override TransactionType Type
        {
            get
            {
                return TransactionType.Transfer;
            }
        }

        public Transfer(decimal amount, Person creator, Account from, Account to) :
            base(amount, creator, from)
        {
            TargetId = to.Id;
        }
    }
}
