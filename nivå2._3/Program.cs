using System;
using System.Diagnostics;
namespace nivå2._3
{
    class Program
    {
        static void Main(string[] args)
        {
            for(int i = 1; i <= 100; i++)
            {
                int tre = i % 3;
                int fem = i % 5;

                if (tre == 0 && fem == 0)
                {
                    Console.WriteLine("FizzBuzz");
                }
                else if (tre == 0)
                {
                    Console.WriteLine("Fizz");
                }
                else if (fem == 0)
                {
                    Console.WriteLine("Buzz");
                }
                else
                {
                    Console.WriteLine(i);
                }

            }
        }
    }
}