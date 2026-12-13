using Bank_Management_System.BusinessLogic.Models;
using Bank_Management_System.Core.Models;
using Bank_Management_System.Core.Models.Interfaces;
using Bank_Management_System.Security.Models;

namespace Bank_Management_System.BusinessLogic.Managers.Interfaces
{
    public interface ICustomerManager
    {
        Customer? GetCustomer(string customerId);
        IReadOnlyList<Customer> GetAllCustomers();
        CustomerResult CreateCustomer(Session session, string name, string? phone, string? email);
        CustomerResult UpdateCustomer(Session session, string customerId, string? phone, string? email);
        CustomerResult DeleteCustomer(Session session, string customerId);
    }
}
