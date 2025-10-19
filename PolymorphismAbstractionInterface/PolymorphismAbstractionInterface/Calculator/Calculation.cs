using System;

namespace Polymorphism_Abstraction__Interface__Namespace__DLL.Calculator
{
    public class Calculation : ICalculation
    {
        public int Calculate(int num1, int num2, char op)
        {
            int result = 0;

            switch (op)
            {
                case '+': return num1 + num2;
                case '-': return num1 - num2;
                case '*': return num1 * num2;
                case '/': return num1 / num2;
                default:
                    Console.WriteLine("Emeliyyat xetasi!");
                    return 0;
            }

        }
    }

    public interface ICalculation
    {
        int Calculate(int num1, int num2, char op);
    }
}
