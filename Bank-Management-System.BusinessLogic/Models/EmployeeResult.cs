using Bank_Management_System.BusinessLogic.Enums;
using Bank_Management_System.Core.Models;

namespace Bank_Management_System.BusinessLogic.Models
{
    public class EmployeeResult
    {
        public EmployeeErrorCode Code { get; }
        public Employee? Value { get; }
        public bool IsSuccess
        {
            get
            {
                return Code == EmployeeErrorCode.Success;
            }
        }

        private EmployeeResult(EmployeeErrorCode code, Employee? value)
        {
            Code = code;
            Value = value;
        }

        public static EmployeeResult Ok(Employee value)
        {
            return new(EmployeeErrorCode.Success, value);
        }

        public static EmployeeResult Ok()
        {
            return new(EmployeeErrorCode.Success, null);
        }

        public static EmployeeResult Fail(EmployeeErrorCode code)
        {
            return new(code, null);
        }
    }
}
