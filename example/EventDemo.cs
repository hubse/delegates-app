using System;

namespace EventDemo
{
    // 1. Define a custom delegate for the event
    public delegate void ThresholdReachedEventHandler(object sender, ThresholdEventArgs e);

    // 2. Custom EventArgs class to carry event data
    public class ThresholdEventArgs : EventArgs
    {
        public int CurrentValue { get; }
        public DateTime TimeReached { get; }

        public ThresholdEventArgs(int value)
        {
            CurrentValue = value;
            TimeReached = DateTime.Now;
        }
    }

    // 3. Class that raises an event
    public class Counter
    {
        private int _value = 0;
        private readonly int _threshold;

        // Declaring the event using custom delegate
        public event ThresholdReachedEventHandler? ThresholdReached;

        public Counter(int threshold)
        {
            _threshold = threshold;
        }

        public void Increment()
        {
            _value++;
            Console.WriteLine($"Value: {_value}");

            if (_value >= _threshold)
            {
                // Raise the event
                OnThresholdReached(new ThresholdEventArgs(_value));
            }
        }

        protected virtual void OnThresholdReached(ThresholdEventArgs e)
        {
            ThresholdReached?.Invoke(this, e);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== EVENTS IN .NET 10 (C# 13) ===\n");

            Counter counter = new Counter(threshold: 5);

            // 4. Subscribing to the event
            counter.ThresholdReached += OnThresholdReached;

            // 5. Incrementing until event triggers
            for (int i = 0; i < 7; i++)
            {
                counter.Increment();
            }

            Console.WriteLine("\nProgram finished.");
        }

        // 6. Event handler method
        static void OnThresholdReached(object sender, ThresholdEventArgs e)
        {
            Console.WriteLine($"\n🔥 EVENT TRIGGERED!");
            Console.WriteLine($"Threshold reached at value: {e.CurrentValue}");
            Console.WriteLine($"Time: {e.TimeReached}\n");
        }
    }
}

