using System;

namespace Polymorphism_Abstraction__Interface__Namespace__DLL.Models
{
    public class Account : IAccount
    {
        public string name;

        public bool Login(string uname, string pass)
        {
            if (uname == "Shaig" && pass == "12345")
            {
                return true;
            }
            return false;
        }

        public void Register(string uname, string pass)
        {
            Console.WriteLine($"Username: {uname}, Password: {pass}");
        }
    }

    public interface IAccount
    {
        void Register(string uname, string pass);

        bool Login(string uname, string pass);

    }
}
