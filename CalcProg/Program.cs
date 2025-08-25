using System;

namespace CalcProg
{
    public delegate double Operation(double x, double y);
    public class  Program
    {
        static void Main()
        {
            Calculator calc = new Calculator();


            try
            {
                Console.WriteLine("===== Simple Calculator =====");
                Console.Write("Enter first number: ");
                double n1 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Enter the operator (+, -, *, /): ");
                char op = Convert.ToChar(Console.ReadLine());
                Console.Write("Enter second number: ");
                double n2 = Convert.ToDouble(Console.ReadLine());

                Operation oper = calc.GetOperation(op);
                double result = oper(n1, n2);
                Console.WriteLine($"Result = {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public class Calculator
        {
            static double Add(double x, double y) => x + y;
            static double Substract(double x, double y) => x - y;
            static double Multiply(double x, double y) => x * y;
            static double Devision(double x, double y)
            {
                if (y != 0)
                    return x / y;
                else
                    throw new DivideByZeroException("Division by zero is not allowed.");
            }

            public Operation GetOperation(char op)
            {
                return op switch
                {
                    '+' => Add,
                    '-' => Substract,
                    '*' => Multiply,
                    '/' => Devision,
                    _ => throw new Exception("Invalid operator")
                };
            }
        }
        
    }
}
