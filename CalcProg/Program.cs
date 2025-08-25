using System;

namespace CalcProg
{
    public class  Program
    {
        static void Main()
        {
            Console.WriteLine("===== Simple Calculator =====");
            Console.Write("Enter first number: ");
            double n1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter the operator (+, -, *, /): ");
            char op = Convert.ToChar(Console.ReadLine());
            Console.Write("Enter second number: ");
            double n2 = Convert.ToDouble(Console.ReadLine());

            double res = 0;

            switch (op)
            {
                case '+':
                    res = n1 + n2;
                    break;
                case '-':
                    res = n1 - n2;
                    break;
                case '*':
                    res = n1 * n2;
                    break;
                case '/':
                    if (n2 != 0)
                        res = n1 / n2;
                    else Console.WriteLine("Error, Devision by zero!");
                    break;
                default:
                    Console.WriteLine("Invalid operator!");
                    break;
            }

            Console.WriteLine($"Result = {res}");

            Console.ReadKey();
        }
    }
}
