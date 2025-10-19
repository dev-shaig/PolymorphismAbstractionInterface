using System;

namespace Polymorphism_Abstraction__Interface__Namespace__DLL.Models
{
    public class Bird : Animal
    {
        public override void Eat()
        {
            Console.WriteLine("Bird eating");
        }
        public override void sound()
        {
            Console.WriteLine("Civ civ");
        }
    }
}
