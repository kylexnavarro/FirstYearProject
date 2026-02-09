using System;
using System.Numerics;
// Pairs Navarro & Anonuevo
namespace SimpleCalculator
{
    class Program
    {
        static void Main()
        {
            int a = 0, b = 2;

            Console.WriteLine($"Addition of {a} to {b} is {Addition(a, b)}");
            Console.WriteLine($"Subtraction of {a} to {b} is {Subtraction(a, b)}");
            Console.WriteLine($"Multiplication of {a} to {b} is {Multiplication(a, b)}");
            if (a == 0)
            {
                Console.WriteLine($"Division of {a} to {b} is not possible");
            }
            else
            {
                Console.WriteLine($"Division of {a} to {b} is {Division(a, b)}");
            }

        }

        static int Addition(int a, int b)
        {
            return a + b;
        }

        static int Subtraction(int a, int b)
        {
            return a - b;
        }

        static int Multiplication(int a, int b)
        {
            return a * b;
        }

        static int Division(int a, int b)
        {
            return a / b;
        }
    }
}