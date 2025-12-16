# Delegates and Events in C#

This repository contains three C# console applications demonstrating the use of delegates and events in .NET. These examples are written for .NET 10 using C# 13 features.

## Examples

### 1. DelegateDemo.cs
This file demonstrates basic delegate usage, including:
- Custom delegate declaration (`MathOperation`)
- Assigning methods to delegates
- Multicast delegates (combining multiple methods)
- Built-in delegates: `Func` and `Action`
- Passing delegates as parameters to methods

The example performs mathematical operations using delegates and showcases how delegates can be used for callbacks and method references.

### 2. EventDemo.cs
This file illustrates event handling in C#:
- Custom delegate for events (`ThresholdReachedEventHandler`)
- Custom `EventArgs` class to pass event data
- Declaring and raising events
- Subscribing to events with event handlers
- Publisher-subscriber pattern

The example uses a `Counter` class that raises an event when a threshold is reached, demonstrating event-driven programming.

### 3. RealWorldDelegateExample.cs
This file provides a practical application of delegates:
- Delegates as payment methods (callbacks)
- Dictionary-based method registration
- Dynamic method invocation
- Error handling for unregistered methods

The example simulates a payment processor where different payment methods (credit card, PayPal, bank transfer) are registered as delegates and invoked dynamically.

## Key Concepts

### Delegates
- Type-safe function pointers
- Can reference methods with matching signatures
- Support multicast (combining multiple methods)
- Built-in types: `Func` (with return value), `Action` (no return value)

### Events
- Special type of delegate for notifications
- Publisher-subscriber pattern
- Use `event` keyword to declare
- Raise events with `?.Invoke()` (null-conditional operator)

### Multicast Delegates
- Combine multiple methods into one delegate
- Executed in order added
- For void methods, all execute; for methods with return values, only last return value is used

## Running the Code

### Prerequisites
- .NET 10 SDK
- C# 13 compatible compiler

### Execution
Each file is a standalone console application. Run them individually using the .NET CLI:

```bash
# Compile and run DelegateDemo.cs
dotnet run DelegateDemo.cs

# Compile and run EventDemo.cs
dotnet run EventDemo.cs

# Compile and run RealWorldDelegateExample.cs
dotnet run RealWorldDelegateExample.cs
```

Alternatively, you can create separate projects for each example:

```bash
# For each example
dotnet new console -n DelegateDemo
# Move the .cs file into the project directory
dotnet run
```

## Output Examples

### DelegateDemo.cs
```
=== DELEGATES IN .NET 10 (C# 13) ===

Add(10, 20) = 30
Multiply(10, 20) = 200

Multicast delegate executed (shows only last return value):
multiCast(5, 3) = 15

Func subtract(20, 5) = 15

Action: Hello from Action delegate!

Adding via delegate parameter
Result = 12

Multiplying via delegate parameter
Result = 24

Program complete.
```

### EventDemo.cs
```
=== EVENTS IN .NET 10 (C# 13) ===

Value: 1
Value: 2
Value: 3
Value: 4
Value: 5

🔥 EVENT TRIGGERED!
Threshold reached at value: 5
Time: 12/25/2024 10:30:45 AM

Value: 6
Value: 7

Program finished.
```

### RealWorldDelegateExample.cs
```
=== REAL WORLD DELEGATES EXAMPLE ===

Processing payment using: CreditCard
Charging credit card: $250
Payment successful.

Processing payment using: PayPal
Redirecting to PayPal for: $1200
Payment successful.

Processing payment using: BankTransfer
Processing bank transfer: $7000
Payment failed.

Payment method 'Unknown' not found.

Program complete.
