using System;

namespace Polymorphism_Abstraction__Interface__Namespace__DLL.Models
{
    public abstract class Animal
    {
        public string Name;

        public abstract void Eat();

        public virtual void sound()
        {
            Console.WriteLine("Animal Sound");
        }

    }
}
