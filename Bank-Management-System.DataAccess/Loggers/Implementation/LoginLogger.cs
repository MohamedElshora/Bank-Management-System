using Bank_Management_System.Core.Models;
using System.Globalization;

namespace Bank_Management_System.DataAccess.Loggers.Implementation
{
    public class LoginLogger : FileLogger<LoginLogEntry>
    {
        public LoginLogger(string filePath) : base(filePath)
        {
        }

        enum LoginLogFields
        {
            TimeStamp,
            Id,
            Permissions,
            IsSuccessful,
            Count // This will always be the last element to represent the number of fields
        }

        protected override bool MatchesId(LoginLogEntry entry, string id)
        {
            return entry.Id == id;
        }

        protected override string Serialize(LoginLogEntry entity)
        {
            ValidateFields(entity.Id, entity.Permissions);
            return $"{entity.TimeStamp:O}|{entity.Id}|{entity.Permissions}|{entity.IsSuccessful}";
        }

        protected override LoginLogEntry Deserialize(string line)
        {
            var parts = line.Split(Delimiter);
            if (parts.Length != (int)LoginLogFields.Count)
            {
                throw new FormatException($"Invalid line format. Expected {LoginLogFields.Count} fields, but got {parts.Length}.");
            }

            DateTime timeStamp = DateTime.Parse(parts[(int)LoginLogFields.TimeStamp], null, DateTimeStyles.RoundtripKind);
            string? id = string.IsNullOrEmpty(parts[(int)LoginLogFields.Id]) ? null : parts[(int)LoginLogFields.Id];
            string? permissions = string.IsNullOrEmpty(parts[(int)LoginLogFields.Permissions]) ? null : parts[(int)LoginLogFields.Permissions];
            bool isSuccessful = bool.Parse(parts[(int)LoginLogFields.IsSuccessful]);

            return new LoginLogEntry(timeStamp, id, permissions, isSuccessful);
        }
    }
}