using System;

namespace DelegateDemo
{
    // 1. Custom delegate declaration
    public delegate int MathOperation(int x, int y);

    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== DELEGATES IN .NET 10 (C# 13) ===\n");

            // 2. Using the custom delegate
            MathOperation add = Add;
            MathOperation multiply = Multiply;

            Console.WriteLine($"Add(10, 20) = {add(10, 20)}");
            Console.WriteLine($"Multiply(10, 20) = {multiply(10, 20)}\n");

            // 3. Multicast delegate (only last return value applies)
            MathOperation multiCast = Add;
            multiCast += Multiply;
            Console.WriteLine("Multicast delegate executed (shows only last return value):");
            Console.WriteLine($"multiCast(5, 3) = {multiCast(5, 3)}\n");

            // 4. Func delegate (built-in delegate with return type)
            Func<int, int, int> subtract = (a, b) => a - b;
            Console.WriteLine($"Func subtract(20, 5) = {subtract(20, 5)}\n");

            // 5. Action delegate (no return value)
            Action<string> printer = message => Console.WriteLine($"Action: {message}");
            printer("Hello from Action delegate!\n");

            // 6. Passing delegates as parameters
            RunOperation("Adding via delegate parameter", Add, 5, 7);
            RunOperation("Multiplying via delegate parameter", Multiply, 4, 6);

            Console.WriteLine("\nProgram complete.");
        }

        // Custom delegate target methods
        static int Add(int x, int y) => x + y;
        static int Multiply(int x, int y) => x * y;

        // Function that takes a delegate as a parameter
        static void RunOperation(string label, MathOperation operation, int a, int b)
        {
            Console.WriteLine(label);
            int result = operation(a, b);
            Console.WriteLine($"Result = {result}\n");
        }
    }
}

