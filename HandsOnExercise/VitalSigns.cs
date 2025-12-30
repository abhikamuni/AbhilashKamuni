using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HandsOnExercise
{
    internal class VitalSigns
    {
        public static void Main(string[] args)
        {
            int?[] HeartRate= new int?[6];
            for (int i = 0; i < HeartRate.Length; i++)
            {
                Console.WriteLine($"Enter the Patient {i + 1} Heart rate : ");
                string num = Console.ReadLine();
                HeartRate[i] = int.Parse(num);
            }
            int avg = 0;
            for (int i = 0;i < HeartRate.Length; i++)
            {
                avg += (int)HeartRate[i];

            }
            if((avg/HeartRate.Length) > 80)
            {
                Console.WriteLine("High average – alert doctor");
            }
            else
            {
                Console.WriteLine("Normal");
            }
        } 
    }
}
