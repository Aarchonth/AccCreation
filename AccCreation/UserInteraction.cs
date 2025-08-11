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
        public static void HandlingLogIn(UserManagment userManagment)
        {
            Console.WriteLine("Name:");
            string name = Console.ReadLine();
            Console.WriteLine("Password:");
            string password = Console.ReadLine();

            Account account = userManagment.LogIn(name, password);
            if (account != null)
            {
                Console.WriteLine("Login hat funktioniert");
                HandlingMenu();
            }
            else { Console.WriteLine("Account doesnt exist"); }
        }
        public static void HandlingMenu()
        {
            Console.WriteLine("Option 1");
            Console.WriteLine("Option 2");
        }
    }
}
