using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccCreation
{
    internal class UserManagment
    {
        public List<Account> Accounts = new List<Account>();
        public void Register(string name, string password)
        {
            Account account = new Account { 
            UserName = name,
            Password = password,
            
            };
            Accounts.Add(account);
        }
    }
}
