namespace Bank_Management_System.Core.Models
{
    public abstract class Person
    {
        public string Name { get; }
        public string Id { get; }
        public string? Phone { get; } = null;
        public string? Email { get; } = null;

        public Person(string name, string id, string? phone, string? email)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(id);
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            Name = name;
            Id = id;
            Phone = phone;
            Email = email;
        }
    }
}
