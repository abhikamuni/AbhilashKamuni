using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CaseStudys
{
    
    class Appointments
    {
        public string PatientName { get; set; }
        public string Department { get; set; }
        public string Doctor { get; set; }
        public string Time { get; set; }
    }

    internal class Appointment
    {
    static void Main()
    {
        List<string> departments = new List<string>
        {
            "General Medicine",
            "Dental",
            "Orthopedics"
        };

        List<string> generalDoctors = new List<string>
        {
            "Dr. A. Kumar",
            "Dr. B. Singh"
        };

        List<string> dentalDoctors = new List<string>
        {
            "Dr. C. Roy",
            "Dr. D. Gupta"
        };

        List<string> timeSlots = new List<string>
        {
            "10:00 AM",
            "11:00 AM",
            "12:00 PM"
        };

        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine("       APPOINTMENT BOOKING SYSTEM");
        Console.WriteLine("--------------------------------------------------");

        Console.Write("Enter Patient Name: ");
        string patientName = Console.ReadLine();

        int deptChoice = 0;
        while (true)
        {
            try
            {
                Console.WriteLine("\nSelect Department:");
                for (int i = 0; i < departments.Count; i++)
                    Console.WriteLine($"{i + 1}. {departments[i]}");

                Console.Write("Enter Choice: ");
                deptChoice = int.Parse(Console.ReadLine());

                if (deptChoice >= 1 && deptChoice <= departments.Count)
                    break;

                Console.WriteLine("Error: Invalid department selection.");
            }
            catch
            {
                Console.WriteLine("Error: Please enter a valid number.");
            }
        }

        List<string> selectedDoctors = new List<string>();

        switch (deptChoice)
        {
            case 1:
                selectedDoctors = generalDoctors;
                break;
            case 2:
                selectedDoctors = dentalDoctors;
                break;
            case 3:
                selectedDoctors = new List<string> { "Dr. Ortho Specialist" };
                break;
        }

        int doctorChoice = 0;
        while (true)
        {
            try
            {
                Console.WriteLine("\nSelect Doctor:");
                for (int i = 0; i < selectedDoctors.Count; i++)
                    Console.WriteLine($"{i + 1}. {selectedDoctors[i]}");

                Console.Write("Enter Choice: ");
                doctorChoice = int.Parse(Console.ReadLine());

                if (doctorChoice >= 1 && doctorChoice <= selectedDoctors.Count)
                    break;

                Console.WriteLine("Error: Invalid doctor selection.");
            }
            catch
            {
                Console.WriteLine("Error: Please enter a valid number.");
            }
        }

        int timeChoice = 0;
        while (true)
        {
            try
            {
                Console.WriteLine("\nSelect Time Slot:");
                for (int i = 0; i < timeSlots.Count; i++)
                    Console.WriteLine($"{i + 1}. {timeSlots[i]}");

                Console.Write("Enter Choice: ");
                timeChoice = int.Parse(Console.ReadLine());

                if (timeChoice >= 1 && timeChoice <= timeSlots.Count)
                    break;

                Console.WriteLine("Error: Invalid time slot selection.");
            }
            catch
            {
                Console.WriteLine("Error: Please enter a valid number.");
            }
        }

        Appointments appointment = new Appointments
        {
            PatientName = patientName,
            Department = departments[deptChoice - 1],
            Doctor = selectedDoctors[doctorChoice - 1],
            Time = timeSlots[timeChoice - 1]
        };

        Console.WriteLine("\n[Booking Confirmed]\n");

        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine("            APPOINTMENT TICKET");
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine($"Patient:    {appointment.PatientName}");
        Console.WriteLine($"Department: {appointment.Department}");
        Console.WriteLine($"Doctor:     {appointment.Doctor}");
        Console.WriteLine($"Time:       {appointment.Time}");
        Console.WriteLine("Status:     Confirmed\n");
        Console.WriteLine("Please arrive 15 mins before your slot.");
        Console.WriteLine("--------------------------------------------------");
    }
}
