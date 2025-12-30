using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CaseStudys
{
    internal class Vitals
    {
    static void Main()
    {
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine("       VITAL SIGNS MONITOR");
        Console.WriteLine("--------------------------------------------------");

        Console.Write("Enter Patient Name: ");
        string patientName = Console.ReadLine();

        double temperature;
        int oxygen;
        int pulse;

        while (true)
        {
            try
            {
                Console.Write("Enter Temperature (C): ");
                temperature = double.Parse(Console.ReadLine());

                if (temperature < 30 || temperature > 45)
                {
                    Console.WriteLine("Error: Temperature value is unrealistic.");
                    continue;
                }
                break;
            }
            catch
            {
                Console.WriteLine("Error: Please enter a valid numeric temperature.");
            }
        }

        while (true)
        {
            try
            {
                Console.Write("Enter Oxygen Level (%): ");
                oxygen = int.Parse(Console.ReadLine());

                if (oxygen < 50 || oxygen > 100)
                {
                    Console.WriteLine("Error: Oxygen level must be between 50 and 100.");
                    continue;
                }
                break;
            }
            catch
            {
                Console.WriteLine("Error: Please enter a valid numeric oxygen level.");
            }
        }

        while (true)
        {
            try
            {
                Console.Write("Enter Pulse Rate (BPM): ");
                pulse = int.Parse(Console.ReadLine());

                if (pulse < 30 || pulse > 200)
                {
                    Console.WriteLine("Error: Pulse rate value is unrealistic.");
                    continue;
                }
                break;
            }
            catch
            {
                Console.WriteLine("Error: Please enter a valid numeric pulse rate.");
            }
        }

        Console.WriteLine("\n[Analyzing Data...]\n");

        string status = CheckStatus(temperature, oxygen, pulse);
        string reason = GetReason(temperature, oxygen, pulse);

        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine("       MEDICAL ASSESSMENT REPORT");
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine($"Patient: {patientName}\n");

        Console.WriteLine("Vitals Recorded:");
        Console.WriteLine($"- Temp:   {temperature} C");
        Console.WriteLine($"- Oxygen: {oxygen} %");
        Console.WriteLine($"- Pulse:  {pulse} BPM\n");

        Console.WriteLine($"Status Assessment: {status}");
        Console.WriteLine($"(Reason: {reason})\n");

        if (status == "CRITICAL / EMERGENCY")
            Console.WriteLine("Action: Immediate medical attention required.");
        else if (status == "OBSERVATION NEEDED")
            Console.WriteLine("Action: Nurse to monitor every hour.");
        else
            Console.WriteLine("Action: Patient vitals are stable.");

        Console.WriteLine("--------------------------------------------------");
    }

    static string CheckStatus(double temp, int oxygen, int pulse)
    {
        if (temp > 39.0 || oxygen < 90 || pulse < 50 || pulse > 120)
            return "CRITICAL / EMERGENCY";
        else if (temp > 37.5 || oxygen < 95 || pulse > 100)
            return "OBSERVATION NEEDED";
        else
            return "NORMAL";
    }

    static string GetReason(double temp, int oxygen, int pulse)
    {
        if (temp > 39.0)
            return "Very High Temperature";
        if (oxygen < 90)
            return "Low Oxygen Level";
        if (pulse < 50 || pulse > 120)
            return "Abnormal Pulse Rate";
        if (temp > 37.5 || oxygen < 95 || pulse > 100)
            return "High Pulse or Elevated Temp";
        return "Vitals Within Normal Range";
    }
}
