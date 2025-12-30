using System;
/*
namespace ArraysTrainingDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "HCA Day 4: Arrays Training Demo";

            Console.WriteLine("========================================");
            Console.WriteLine("     HCA HEALTHCARE - ARRAYS TRAINING");
            Console.WriteLine("     Simple Step-by-Step Examples");
            Console.WriteLine("========================================\n");

            // FIRST EXAMPLE: Directly in Program.cs - Most Basic Integer Array
            Console.WriteLine("EXAMPLE 1: Basic Integer Array (Direct in Program.cs)");
            Console.WriteLine("=====================================================");

            // Create array of 5 integers - contiguous memory
            int[] patientIds = new int[5];

            // Fill the array
            patientIds[0] = 1001;  // Index 0
            patientIds[1] = 1002;
            patientIds[2] = 1003;
            patientIds[3] = 1004;
            patientIds[4] = 1005;  // Index 4

            // Display
            Console.WriteLine("Patient IDs in the array:");
            for (int i = 0; i < patientIds.Length; i++)
            {
                Console.WriteLine($"  Position {i}: ID {patientIds[i]}");
            }

            Console.WriteLine("\nThis array uses contiguous memory - fast access!");
            Console.WriteLine("\nPress any key to continue to other examples...");
            Console.ReadKey();
            Console.Clear();

            // Now run other examples from separate classes
            StringArrayExample.Run();
            ShortInitializationExample.Run();
            DifferentTypesOfArraysExample.Run();
            ArrayExceptionsExample.Run();

            Console.WriteLine("\nAll examples completed!");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}*/


using System;
using System.Collections.Generic;

namespace ForeachLimitationDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== FOREACH LIMITATION DEMO ===");

            // Create a list of patients
            List<string> patients = new List<string>
            {
                "John",
                "Jane",
                "Alice",
                "Jane"
            };

            Console.WriteLine("\nInitial List:");
            PrintList(patients);

            // Example 1: Modifying list inside foreach (commented to avoid crash)

            //foreach (string p in patients)
            //{
            //    if (p == "Jane")
            //    {
            //        patients.Remove(p); // This will throw InvalidOperationException
            //    }
            //}


            Console.WriteLine("\nForeach example is commented because it will crash.");

            
            // Example 2: Correct way using for loop
            for (int i = patients.Count - 1; i >= 0; i--)
            {
                if (patients[i] == "Jane")
                {
                    patients.RemoveAt(i);
                }
            }

            Console.WriteLine("\nAfter removing 'Jane' using for loop:");
            PrintList(patients);

            Console.WriteLine("\nProgram completed safely.");
        }

        // Reusable method to print list contents
        static void PrintList(List<string> list)
        {
            foreach (var item in list)
            {
                Console.WriteLine(item);
            }
        }
    }
}
