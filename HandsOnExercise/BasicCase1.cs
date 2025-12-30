using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace HandsOnExercise
{
    internal class BasicCase1
    {
        public static void Main(string[] args)
        {
            string[] medicationNames = { "Aspirin", "Ibuprofen", "Paracetamol", "Amoxicillin", "Lisinopril" };
            int[] units = new int[5];
            int i = 0;
            foreach (var name in medicationNames)
            {
                Console.WriteLine($"Enter Quantity for  {name}");
                units[i] = Convert.ToInt32(Console.ReadLine());
                i++;

            }
            for (int i = 0; i < 5; i++)
            {
                if (units[i] < 10)
                {
                    Console.WriteLine($"Medication {medicationNames[i]}: Low stock – reorder");
                }
                else
                {
                    Console.WriteLine($"Medication {medicationNames[i]}: Sufficient");
                }
            }
        }
    }
}
