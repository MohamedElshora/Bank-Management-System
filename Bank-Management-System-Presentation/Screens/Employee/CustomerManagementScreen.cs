using Bank_Management_System.BusinessLogic.Managers.Interfaces;
using CustomerModel = Bank_Management_System.Core.Models.Customer;
using Bank_Management_System.Presentation.Screens.Base;
using Bank_Management_System.Security.Models;

namespace Bank_Management_System.Presentation.Screens.Employee
{
    public class CustomerManagementScreen : Screen
    {
        private readonly Session _session;
        private readonly ICustomerManager _customerManager;

        public CustomerManagementScreen(Session session, ICustomerManager customerManager) : base("Customer Management")
        {
            _session = session;
            _customerManager = customerManager;
        }

        public override void Show()
        {
            RenderHeader();
            Console.WriteLine("1. Create customer");
            Console.WriteLine("2. Update customer");
            Console.WriteLine("3. Delete customer");
            Console.WriteLine("4. Get customer");
            Console.WriteLine("5. Get all customers");
            string choice = Read("Select an operation");

            switch (choice)
            {
                case "1": CreateCustomer(); break;
                case "2": UpdateCustomer(); break;
                case "3": DeleteCustomer(); break;
                case "4": GetCustomer(); break;
                case "5": GetAllCustomers(); break;
                default: ShowError("Invalid input."); break;
            }
            Pause();
        }

        private void CreateCustomer()
        {
            string name = Read("Name");
            string? phone = ReadOptional("Phone (optional)");
            string? email = ReadOptional("Email (optional)");
            try
            {
                var result = _customerManager.CreateCustomer(_session, name, phone, email);
                ShowResult(result.IsSuccess, result.Code);
                if (result.Value is not null)
                    ShowCustomer(result.Value);
            }
            catch (FormatException)
            {
                ShowError("The input contains a character that cannot be stored. Please remove the '|' character and try again.");
            }
        }

        private void UpdateCustomer()
        {
            string id = Read("Customer ID");
            string? phone = ReadOptional("New phone (blank to clear)");
            string? email = ReadOptional("New email (blank to clear)");
            try
            {
                var result = _customerManager.UpdateCustomer(_session, id, phone, email);
                ShowResult(result.IsSuccess, result.Code);
                if (result.Value is not null)
                    ShowCustomer(result.Value);
            }
            catch (FormatException)
            {
                ShowError("The input contains a character that cannot be stored. Please remove the '|' character and try again.");
            }
        }

        private void DeleteCustomer()
        {
            string id = Read("Customer ID");
            var result = _customerManager.DeleteCustomer(_session, id);
            ShowResult(result.IsSuccess, result.Code);
        }

        private void GetCustomer()
        {
            string id = Read("Customer ID");
            CustomerModel? customer = _customerManager.GetCustomer(id);
            if (customer is null)
                ShowError("Customer not found.");
            else
                ShowCustomer(customer);
        }

        private void GetAllCustomers()
        {
            IReadOnlyList<CustomerModel> customers = _customerManager.GetAllCustomers();
            if (customers.Count == 0)
                Console.WriteLine("No customers found.");
            foreach (CustomerModel customer in customers)
                ShowCustomer(customer);
        }

        private static void ShowCustomer(CustomerModel customer)
        {
            string phone = customer.Phone is null ? "-" : customer.Phone;
            string email = customer.Email is null ? "-" : customer.Email;
            Console.WriteLine($"ID: {customer.Id} | Name: {customer.Name} | Phone: {phone} | Email: {email}");
        }
    }
}
