using Polymorphism_Abstraction__Interface__Namespace__DLL.Calculator;
using Polymorphism_Abstraction__Interface__Namespace__DLL.Models;
using System;

namespace Polymorphism_Abstraction__Interface__Namespace__DLL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Dog dog = new();
            //dog.Sound();

            //Bird bird = new();
            //bird.Sound();

            //Dog dog = new Dog();
            //dog.Eat();

            //Bird bird = new();
            //bird.Eat();

            //test1 test = new();
            //test.name = "Test";

            //Account account = new();
            //account.Register("Shaig", "12345");
            //bool result = account.Login("Shaig", "12345");

            ////Console.WriteLine(result);

            //if (result )
            //{
            //    Console.WriteLine("Ugurlu");
            //}

            //else
            //{
            //    Console.WriteLine("Ugursuz");
            //}

            Calculation calculation = new();
            int result = calculation.Calculate(4, 5, '*');
            Console.WriteLine(result);



        }
    }
}
