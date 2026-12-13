using Bank_Management_System.Core.Models;
using Bank_Management_System.Core.Models.Interfaces;

namespace Bank_Management_System.Security.Models
{
    public class Session
    {
        public Person CurrentUser { get; }
        public Account? ActiveAccount { get; private set; }
        public DateTime LoginTimestamp { get; } = DateTime.UtcNow;
        public bool IsActive { get; private set; } = true;

        public Session(Person currentUser, Account? activeAccount)
        {
            CurrentUser = currentUser;
            ActiveAccount = activeAccount;
        }

        internal void Clear()
        {
            IsActive = false;
            ActiveAccount = null;
        }
    }
}