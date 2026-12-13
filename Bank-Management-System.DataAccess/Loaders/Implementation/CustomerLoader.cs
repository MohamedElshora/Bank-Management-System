using Bank_Management_System.Core.Models;
using Bank_Management_System.Core.Models.Interfaces;

namespace Bank_Management_System.DataAccess.Loaders.Implementation
{
    public class CustomerLoader : FileLoader<Customer>
    {
        public CustomerLoader(string filePath) : base(filePath)
        {
        }
        protected override string GetId(Customer entity)
        {
            return entity.Id;
        }
        protected override string Serialize(Customer entity)
        {
            ValidateFields(entity.Id, entity.Name, entity.Email, entity.Phone);
            return $"{entity.Id}|{entity.Name}|{entity.Email}|{entity.Phone}";
        }

        enum CustomerFields
        {
            Id,
            Name,
            Email,
            Phone,
            Count // This will always be the last element to represent the number of fields
        }

        protected override Customer Deserialize(string line)
        {
            var parts = line.Split(Delimiter);
            if (parts.Length != (int)CustomerFields.Count)
                throw new FormatException($"Invalid data format: {line}");

            string id = parts[(int)CustomerFields.Id];
            string name = parts[(int)CustomerFields.Name];
            string? email = string.IsNullOrEmpty(parts[(int)CustomerFields.Email]) ? null : parts[(int)CustomerFields.Email];
            string? phone = string.IsNullOrEmpty(parts[(int)CustomerFields.Phone]) ? null : parts[(int)CustomerFields.Phone];

            return new Customer(name, id, phone, email);
        }
        public override IReadOnlyList<Customer> GetAll()
        {
            return Items.AsReadOnly();
        }
    }
}
