using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccCreation
{
    internal class UserInteraction
    {
        public static void HandlingRegister(UserManagment userManagment) 
        {
            Console.WriteLine("Name:");
            string name = Console.ReadLine();
            Console.WriteLine("Password:");
            string password = Console.ReadLine();

            userManagment.Register(name, password);
        }
    }
}
