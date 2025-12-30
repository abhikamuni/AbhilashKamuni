using System;

namespace HandsOnExercise
{
    class AvailabilityCheck
    {
        public static void Main(string[] args)
        {
            string[] Doctor = { "Smith", "Johnson", "Lee", "Garcia", "Patel" };
            bool flag = false;
            Console.Write("Enter the Docter name ");
            string name = Console.ReadLine();
            for (int i = 0; i < Doctor.Length; i++)
            {
                string name1 = Doctor[i];
                if (name.ToLower() == name.ToLower()) { flag = true; break; }
            }
            if (flag)
            {
                Console.WriteLine("Docter is available");
            }
            else
            {
                Console.WriteLine("Docter not available");
            }
        }
    }
}