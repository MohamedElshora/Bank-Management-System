using Bank_Management_System.Core.Enums;
using Bank_Management_System.Core.Models;
using Bank_Management_System.Core.Models.Interfaces;
using System.Globalization;

namespace Bank_Management_System.DataAccess.Loggers.Implementation
{
    public class TransactionLogger : FileLogger<TransactionLogEntry>, ITransactionLogger
    {
        public TransactionLogger(string filePath) : base(filePath)
        {
        }

        enum TransactionLogFields
        {
            TimeStamp,
            Type,
            CreatorId,
            SourceId,
            TargetId,
            Amount,
            IsSuccessful,
            Code,
            Count // This will always be the last element to represent the number of fields
        }

        public IReadOnlyList<TransactionLogEntry> ReadByPerson(string personId)
        {
            return Entries.Where(e => e.CreatorId == personId).ToList().AsReadOnly();
        }

        public IReadOnlyList<TransactionLogEntry> ReadByAccount(string accountId)
        {
            return Entries.Where(e => e.SourceId == accountId || e.TargetId == accountId).ToList().AsReadOnly();
        }

        protected override bool MatchesId(TransactionLogEntry entry, string id)
        {
            return entry.SourceId == id || entry.TargetId == id || entry.CreatorId == id;
        }

        protected override string Serialize(TransactionLogEntry entity)
        {
            ValidateFields(entity.Type, entity.CreatorId, entity.SourceId, entity.TargetId);
            return $"{entity.TimeStamp:O}|{entity.Type}|{entity.CreatorId}|{entity.SourceId}|{entity.TargetId}|{entity.Amount}|{entity.IsSuccessful}|{entity.Code}";
        }

        protected override TransactionLogEntry Deserialize(string line)
        {
            var parts = line.Split(Delimiter);
            if (parts.Length != (int)TransactionLogFields.Count)
            {
                throw new FormatException($"Invalid line format. Expected {TransactionLogFields.Count} fields, but got {parts.Length}.");
            }

            DateTime timeStamp = DateTime.Parse(parts[(int)TransactionLogFields.TimeStamp], null, DateTimeStyles.RoundtripKind);
            string type = parts[(int)TransactionLogFields.Type];
            string creatorId = parts[(int)TransactionLogFields.CreatorId];
            string sourceId = parts[(int)TransactionLogFields.SourceId];
            string? targetId = string.IsNullOrEmpty(parts[(int)TransactionLogFields.TargetId]) ? null : parts[(int)TransactionLogFields.TargetId];
            decimal amount = decimal.Parse(parts[(int)TransactionLogFields.Amount]);
            bool isSuccessful = bool.Parse(parts[(int)TransactionLogFields.IsSuccessful]);
            TransactionErrorCode code = Enum.Parse<TransactionErrorCode>(parts[(int)TransactionLogFields.Code]);

            return new TransactionLogEntry(timeStamp, type, creatorId, sourceId, targetId, amount, isSuccessful, code);
        }
    }
}