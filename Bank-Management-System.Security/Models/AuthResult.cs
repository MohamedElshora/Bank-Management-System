using Bank_Management_System.Security.Enums;

namespace Bank_Management_System.Security.Models
{
    public class AuthResult
    {
        public AuthErrorCode Code { get; }
        public Session? Value { get; }
        public bool IsSuccess
        {
            get
            {
                return Code == AuthErrorCode.Success;
            }
        }

        private AuthResult(AuthErrorCode code, Session? value)
        {
            Code = code;
            Value = value;
        }

        public static AuthResult Ok(Session value)
        {
            return new(AuthErrorCode.Success, value);
        }

        public static AuthResult Fail(AuthErrorCode code)
        {
            return new(code, null);
        }
    }
}