using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HandsOnExercise
{
    internal class SymptomChecker
    {
        public static void Main(string[] args)
        {
            List<int> symptom = new List<int>();
            int HighPriority = 0;
            int avg = 0;
            int max = 0;
            Console.WriteLine("Enter the numbers (to exit enter -1) :");
            while (true)
            {
               
                int num = int.Parse(Console.ReadLine());
                if (num != -1)
                {
                    if ( num >70)
                    {
                        max = max + 1;
                    }
                    symptom.Add(num);
                    avg += num;

                }
                else { break; }

            }
            Console.WriteLine("High - Priority :" + max);
            Console.WriteLine("average : " +avg/(symptom.Count));
            symptom.Sort();
            foreach (int n in symptom)
            {
                Console.Write(n + " ");
            }
        }
    }
}
