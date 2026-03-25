using System;

namespace SimpleCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Pro Calculator ---");
            bool running = true;

            while (running)
            {
                try
                {
                    Console.Write("\nEnter first number (or 'exit' to quit): ");
                    string input1 = Console.ReadLine();
                    if (input1.ToLower() == "exit") break;

                    if (!double.TryParse(input1, out double n1))
                    {
                        Console.WriteLine("Error: Invalid number.");
                        continue;
                    }

                    Console.Write("Enter operation (+, -, *, /): ");
                    string op = Console.ReadLine();

                    Console.Write("Enter second number: ");
                    if (!double.TryParse(Console.ReadLine(), out double n2))
                    {
                        Console.WriteLine("Error: Invalid number.");
                        continue;
                    }

                    double result = 0;
                    switch (op)
                    {
                        case "+": result = Add(n1, n2); break;
                        case "-": result = Subtract(n1, n2); break;
                        case "*": result = Multiply(n1, n2); break;
                        case "/": result = Divide(n1, n2); break;
                        default:
                            Console.WriteLine("Invalid operation.");
                            continue;
                    }

                    Console.WriteLine($"Result: {result}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
            Console.WriteLine("Goodbye!");
        }

        static double Add(double a, double b) => a + b;
        static double Subtract(double a, double b) => a - b;
        static double Multiply(double a, double b) => a * b;

        static double Divide(double a, double b)
        {
            if (b == 0)
            {
                throw new Exception("Division by zero is mathematically impossible.");
            }
            return a / b;
        }
    }
}