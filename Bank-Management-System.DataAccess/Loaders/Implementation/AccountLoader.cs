using Bank_Management_System.Core.Models;
using Bank_Management_System.Core.Models.Interfaces;

namespace Bank_Management_System.DataAccess.Loaders.Implementation
{
    public class AccountLoader : FileLoader<Account>
    {
        public AccountLoader(string filePath) : base(filePath)
        {
        }

        protected override string GetId(Account entity)
        {
            return entity.Id;
        }

        public override IReadOnlyList<Account> GetAll()
        {
            return Items.AsReadOnly();
        }

        enum AccountFields
        {
            Id,
            Pin,
            OwnerId,
            Balance,
            IsFrozen,
            Count // This will always be the last element to represent the number of fields
        }

        protected override string Serialize(Account entity)
        {
            ValidateFields(entity.Id, entity.Pin, entity.OwnerId);
            return $"{entity.Id}|{entity.Pin}|{entity.OwnerId}|{entity.Balance}|{entity.IsFrozen}";
        }

        protected override Account Deserialize(string line)
        {
            var parts = line.Split(Delimiter);
            if (parts.Length != (int)AccountFields.Count)
            {
                throw new FormatException($"Invalid line format. Expected {AccountFields.Count} fields, but got {parts.Length}.");
            }

            string id = parts[(int)AccountFields.Id];
            string pin = parts[(int)AccountFields.Pin];
            string ownerId = parts[(int)AccountFields.OwnerId];
            decimal balance = decimal.Parse(parts[(int)AccountFields.Balance]);
            bool isFrozen = bool.Parse(parts[(int)AccountFields.IsFrozen]);

            return new Account(id, pin, ownerId, balance, isFrozen);
        }
    }
}
