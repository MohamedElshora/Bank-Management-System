using Bank_Management_System.BusinessLogic.Enums;
using Bank_Management_System.Core.Models;

namespace Bank_Management_System.BusinessLogic.Models
{
    public class CustomerResult
    {
        public CustomerErrorCode Code { get; }
        public Customer? Value { get; }
        public bool IsSuccess
        {
            get
            {
                return Code == CustomerErrorCode.Success;
            }
        }

        private CustomerResult(CustomerErrorCode code, Customer? value)
        {
            Code = code;
            Value = value;
        }

        public static CustomerResult Ok(Customer value)
        {
            return new(CustomerErrorCode.Success, value);
        }

        public static CustomerResult Ok()
        {
            return new(CustomerErrorCode.Success, null);
        }

        public static CustomerResult Fail(CustomerErrorCode code)
        {
            return new(code, null);
        }
    }
}
