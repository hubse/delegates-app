using System;
using System.Collections.Generic;

namespace RealWorldDelegateExample
{
    // Delegate: represents a payment method (callback function)
    public delegate bool PaymentMethod(decimal amount);

    class PaymentProcessor
    {
        private readonly Dictionary<string, PaymentMethod> _methods =
            new Dictionary<string, PaymentMethod>();

        // Register a payment method
        public void Register(string name, PaymentMethod method)
        {
            _methods[name] = method;
        }

        // Process payment using selected method
        public void ProcessPayment(string methodName, decimal amount)
        {
            if (_methods.TryGetValue(methodName, out PaymentMethod method))
            {
                Console.WriteLine($"Processing payment using: {methodName}");
                bool success = method(amount);

                Console.WriteLine(success
                    ? "Payment successful.\n"
                    : "Payment failed.\n");
            }
            else
            {
                Console.WriteLine($"Payment method '{methodName}' not found.\n");
            }
        }
    }

    class Program
    {
        // Actual payment method implementations

        static bool PayByCreditCard(decimal amount)
        {
            Console.WriteLine($"Charging credit card: ${amount}");
            return true; // success
        }

        static bool PayByPayPal(decimal amount)
        {
            Console.WriteLine($"Redirecting to PayPal for: ${amount}");
            return true;
        }

        static bool PayByBankTransfer(decimal amount)
        {
            Console.WriteLine($"Processing bank transfer: ${amount}");
            return amount <= 5000; // failure if amount too high
        }

        static void Main()
        {
            Console.WriteLine("=== REAL WORLD DELEGATES EXAMPLE ===\n");

            PaymentProcessor processor = new PaymentProcessor();

            // Register payment methods (delegates)
            processor.Register("CreditCard", PayByCreditCard);
            processor.Register("PayPal", PayByPayPal);
            processor.Register("BankTransfer", PayByBankTransfer);

            // Process payments
            processor.ProcessPayment("CreditCard", 250);
            processor.ProcessPayment("PayPal", 1200);
            processor.ProcessPayment("BankTransfer", 7000); // fails
            processor.ProcessPayment("Unknown", 100);       // not registered

            Console.WriteLine("Program complete.");
        }
    }
}

