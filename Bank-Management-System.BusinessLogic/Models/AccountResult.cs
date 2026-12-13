using Bank_Management_System.BusinessLogic.Enums;
using Bank_Management_System.Core.Models;
namespace Bank_Management_System.BusinessLogic.Models
{
    public class AccountResult
    {
        public AccountErrorCode Code { get; }
        public Account? Value { get; }
        public bool IsSuccess
        {
            get
            {
                return Code == AccountErrorCode.Success;
            }
        }

        private AccountResult(AccountErrorCode code, Account? value)
        {
            Code = code;
            Value = value;
        }

        public static AccountResult Ok(Account value)
        {
            return new(AccountErrorCode.Success, value);
        }

        public static AccountResult Ok()
        {
            return new(AccountErrorCode.Success, null);
        }

        public static AccountResult Fail(AccountErrorCode code)
        {
            return new(code, null);
        }
    }
}
