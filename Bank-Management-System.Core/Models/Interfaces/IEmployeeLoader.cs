namespace Bank_Management_System.Core.Models.Interfaces
{
    public interface IEmployeeLoader : ILoader<Employee>
    {
        Employee? GetByUserName(string userName);
    }
}
