using System;
namespace Task10
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter first number: ");
            double n1 = double.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            double n2 = double.Parse(Console.ReadLine());

            Console.Write("Enter operator (+, -, *, /, %): ");
            char op = char.Parse(Console.ReadLine());

            switch (op)
            {
                case '+':
                    Console.WriteLine("Result: " + (n1 + n2));
                    break;
                case '-':
                    Console.WriteLine("Result: " + (n1 - n2));
                    break;
                case '*':
                    Console.WriteLine("Result: " + (n1 * n2));
                    break;
                case '/':
                    if (n2 != 0) { Console.WriteLine("Result: " + (n1 / n2)); }
                    else { Console.WriteLine("Cannot divide by zero"); }
                    break;
                case '%':
                    if (n2 != 0) { Console.WriteLine("Result: " + (n1 % n2)); }
                    else { Console.WriteLine("Cannot divide by zero"); }
                    break;
                default:
                    Console.WriteLine("Invalid operator");
                    break;
            }
            Console.ReadKey();
        }
    }
}