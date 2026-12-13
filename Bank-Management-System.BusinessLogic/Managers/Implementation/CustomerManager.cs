using Bank_Management_System.BusinessLogic.Enums;
using Bank_Management_System.BusinessLogic.Managers.Interfaces;
using Bank_Management_System.BusinessLogic.Models;
using Bank_Management_System.Core.Enums;
using Bank_Management_System.Core.Models;
using Bank_Management_System.Core.Models.Interfaces;
using Bank_Management_System.Core.Utilities;
using Bank_Management_System.Security.Models;

namespace Bank_Management_System.BusinessLogic.Managers.Implementation
{
    public class CustomerManager : ICustomerManager
    {
        private readonly ILoader<Customer> _customerLoader;
        private readonly ILoader<Account> _accountLoader;

        public CustomerManager(
            ILoader<Customer> customerLoader,
            ILoader<Account> accountLoader)
        {
            ArgumentNullException.ThrowIfNull(customerLoader);
            ArgumentNullException.ThrowIfNull(accountLoader);

            _customerLoader = customerLoader;
            _accountLoader = accountLoader;
        }

        public Customer? GetCustomer(string customerId)
        {
            if (string.IsNullOrWhiteSpace(customerId))
                return null;

            return _customerLoader.GetById(customerId);
        }

        public IReadOnlyList<Customer> GetAllCustomers()
        {
            return _customerLoader.GetAll();
        }

        public CustomerResult CreateCustomer(Session session, string name, string? phone, string? email)
        {
            if (ManagerHelpers.NotAuthorized(session, EmployeePermission.AddCustomer))
                return CustomerResult.Fail(CustomerErrorCode.Unauthorized);

            if (string.IsNullOrWhiteSpace(name))
            {
                return CustomerResult.Fail(CustomerErrorCode.InvalidInput);
            }

            string id = IdGenerator.NewCustomerId();
            var customer = new Customer(
                name.Trim(),
                id,
                ManagerHelpers.NormalizeOptional(phone),
                ManagerHelpers.NormalizeOptional(email));

            _customerLoader.Add(customer);
            return CustomerResult.Ok(customer);
        }

        public CustomerResult UpdateCustomer(Session session, string customerId, string? phone, string? email)
        {
            if (ManagerHelpers.NotAuthorized(session, EmployeePermission.EditCustomer))
                return CustomerResult.Fail(CustomerErrorCode.Unauthorized);

            if (string.IsNullOrWhiteSpace(customerId))
            {
                return CustomerResult.Fail(CustomerErrorCode.InvalidInput);
            }

            var customer = _customerLoader.GetById(customerId);
            if (customer is null)
                return CustomerResult.Fail(CustomerErrorCode.NotFound);

            var updated = new Customer(
                customer.Name,
                customer.Id,
                ManagerHelpers.NormalizeOptional(phone),
                ManagerHelpers.NormalizeOptional(email));

            _customerLoader.Update(updated);
            return CustomerResult.Ok(updated);
        }

        public CustomerResult DeleteCustomer(Session session, string customerId)
        {
            if (ManagerHelpers.NotAuthorized(session, EmployeePermission.DeleteCustomer))
                return CustomerResult.Fail(CustomerErrorCode.Unauthorized);

            if (string.IsNullOrWhiteSpace(customerId))
                return CustomerResult.Fail(CustomerErrorCode.InvalidInput);

            var customer = _customerLoader.GetById(customerId);
            if (customer is null)
                return CustomerResult.Fail(CustomerErrorCode.NotFound);

            bool hasAccounts = _accountLoader.GetAll().Any(a => a.OwnerId == customerId);
            if (hasAccounts)
                return CustomerResult.Fail(CustomerErrorCode.CustomerHasAccounts);

            _customerLoader.Delete(customerId);
            return CustomerResult.Ok();
        }

    }
}