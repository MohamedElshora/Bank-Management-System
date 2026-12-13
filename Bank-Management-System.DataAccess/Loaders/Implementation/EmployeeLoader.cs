using Bank_Management_System.Core.Enums;
using Bank_Management_System.Core.Models;
using Bank_Management_System.Core.Models.Interfaces;

namespace Bank_Management_System.DataAccess.Loaders.Implementation
{
    public class EmployeeLoader : FileLoader<Employee>, IEmployeeLoader
    {
        public EmployeeLoader(string filePath) : base(filePath)
        {
        }

        public Employee? GetByUserName(string userName)
        {
            return Items.FirstOrDefault(e => e.UserName.Equals(userName, StringComparison.OrdinalIgnoreCase));
        }

        protected override string GetId(Employee entity)
        {
            return entity.Id;
        }
        protected override string Serialize(Employee entity)
        {
            ValidateFields(entity.Id, entity.Name, entity.UserName, entity.Password, entity.Email, entity.Phone);
            return $"{entity.Id}|{entity.Name}|{entity.UserName}|{entity.Password}|{entity.Email}|{entity.Phone}|{entity.Permissions}";
        }

        enum EmployeeFields
        {
            Id,
            Name,
            UserName,
            Password,
            Email,
            Phone,
            Permissions,
            Count // This will always be the last element to represent the number of fields
        }

        protected override Employee Deserialize(string line)
        {
            var parts = line.Split(Delimiter);
            if (parts.Length != (int)EmployeeFields.Count)
                throw new FormatException($"Invalid data format: {line}");

            string id = parts[(int)EmployeeFields.Id];
            string name = parts[(int)EmployeeFields.Name];
            string userName = parts[(int)EmployeeFields.UserName];
            string password = parts[(int)EmployeeFields.Password];
            string? email = string.IsNullOrEmpty(parts[(int)EmployeeFields.Email]) ? null : parts[(int)EmployeeFields.Email];
            string? phone = string.IsNullOrEmpty(parts[(int)EmployeeFields.Phone]) ? null : parts[(int)EmployeeFields.Phone];

            EmployeePermission permissions = Enum.Parse<EmployeePermission>(parts[(int)EmployeeFields.Permissions]);

            return new Employee(name, id, phone, email, userName, password, permissions);
        }
        public override IReadOnlyList<Employee> GetAll()
        {
            return Items.AsReadOnly();
        }
    }
}
