using Microsoft.VisualBasic;
using System;

namespace Polymorphism_Abstraction__Interface__Namespace__DLL.Models
{
    public class Dog : Animal
    {
        public override void Eat()
        {
            Console.WriteLine("Dog Eating");
        }

        public override void sound()
        {
            Console.WriteLine("Hav hav");
        }

    }
}
