using System;
public class Program
{
    private static int GetValidatedChoice()
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (int.TryParse(input, out int choice))
            {
                if (choice >= 1 && choice <= maxChoice)
                {
                    return choice;
                }
                else
                {
                    Console.WriteLine("[Error] Invalid choice. Please select a number between 1 and " + maxChoice + ".");
                }
            }
            else
            {
                Console.WriteLine("[Error] Invalid input. Please enter a number.");
            }
        }
    }
    public static void main(string[] args)
    {
        /*
        Patient Name
- Body Temperature (Celsius)
- Oxygen Level (%)
- Pulse Rate (BPM)
        */
        int Temp =0;
        int Oxygen = 0;
        int pulse = 0;
        Console.Write("Entar the Patient name :");
        string Patientname = Console.ReadLine();
        while (true)
        {
            Console.Write("Enter Body Temperature(Celsius) :");
            string num1 = Console.ReadLine();
            if (int.TryParse(num1, out int BodyTemp))
            {
                if((BodyTemp > 20) || (BodyTemp < 40))
                {
                     Temp = BodyTemp;
                    break;
                }
                else
                {
                    Console.WriteLine("humun temperature must be between 20 to 40 ");

                }
            }
            else
            {
                 Console.WriteLine("[Error] Invalid input. Please enter a number.");
            }

        }

        while (true)
        {
            Console.Write("Enter Oxygen level :");
            string num2 = Console.ReadLine();
            if (int.TryParse(num2, out int Oxe))
            {
                if(Oxe < 150)
                {
                     Oxygen = Oxe;
                    break;
                }
                else
                {
                    Console.WriteLine("Oxegen must be less then 150 ");

                }
            }
            else
            {
                 Console.WriteLine("[Error] Invalid input. Please enter a number.");
            }

        }
        while (true)
        {
            Console.Write("Enter pulse of petient :");
            string num3 = Console.ReadLine();
            if (int.TryParse(num3, out int Pulse))
            {
                pulse = Pulse;
            }
            else
            {
                 Console.WriteLine("[Error] Invalid input. Please enter a number.");
            }

        }


        Console.WriteLine("[Analyzing Data...]");

        /*
        
        Critical/Emergency:
- Temperature > 39.0 OR
- Oxygen < 90 OR
- Pulse < 50 OR Pulse > 120

Observation Needed:
- Temperature > 37.5 OR
- Oxygen < 95 OR
- Pulse > 100

Normal:
- If none of the above conditions are met.

*/      


        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine("         MEDICAL ASSESSMENT REPORT");
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine();

        Console.WriteLine();
        Console.WriteLine($"Patient Name :{Patientname}");
/*
Vitals Recorded:
- Temp:   38.2 C
- Oxygen: 96 %
- Pulse:  105 BPM
*/
        Console.WriteLine("Vitals Recorded :");
        Console.WriteLine($"-Temp : {Temp} C");
        Console.WriteLine($"Oxygen : {Oxygen} %");
        Console.WriteLine($"Pulse :{pulse} BPM");
        if(Temp>39.0 || Oxygen <90 ||pulse<50|| pulse > 120)
        {
            Console.WriteLine("Critical");
        }
        else if(Temp>37.5 || Oxegen <95 || pulse>100)
        {
            Console.WriteLine("Observation Needed ");
        }
        else
        {
            Console.WriteLine("Normal");
        }

    }
}