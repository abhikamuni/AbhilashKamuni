// ==============================================================================
// FILE: Program.cs
// TITLE: Source → Build → Run Demo in .NET
//
// DESCRIPTION:
// Demonstrates the complete lifecycle of a .NET console application:
//
//   1. Console output and user input
//   2. How code behaves when executed
//   3. Data processing (square of a number)
//   4. End-of-program flow
// ------------------------------------------------------------------------------
// SECTION 1: Display welcome text.
// ------------------------------------------------------------------------------
Console.WriteLine("=== .NET Source → Build → Run Demonstration ===");

// ------------------------------------------------------------------------------
// SECTION 2: Take user input (name)
// ------------------------------------------------------------------------------
Console.Write("Enter your name: ");
string? name = Console.ReadLine();   // ReadLine returns a nullable string

Console.WriteLine("Welcome, " + name + "!");


// ------------------------------------------------------------------------------
// SECTION 3: Ask the user for a number → compute square → display output
// ------------------------------------------------------------------------------
Console.Write("\nEnter a number to square: ");

string? numberText = Console.ReadLine();    // input as string
int number = Convert.ToInt32(numberText);   // convert to int

int square = number * number;               // compute square

Console.WriteLine("The square of " + number + " is " + square + ".");

// ------------------------------------------------------------------------------
// SECTION 4: End of program message
// ------------------------------------------------------------------------------
Console.WriteLine("\nExecution complete. Press ENTER to exit.");
Console.ReadLine(); // prevents window from closing immediately

