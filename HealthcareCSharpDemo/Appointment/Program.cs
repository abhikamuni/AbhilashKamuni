

using System;
using System.Collections.Generic;
using System.Linq;

public class AppointmentSystem
{

    private static readonly List<string> Departments = new List<string>
    {
        "General Medicine", "Dental", "Orthopedics"
    };

    private static readonly List<List<string>> Doctors = new List<List<string>>
    {
        new List<string> { "Dr. A. Kumar", "Dr. B. Singh" }, 
        new List<string> { "Dr. C. Roy", "Dr. D. Gupta" },   
        new List<string> { "Dr. E. Khan", "Dr. F. Lee" }    
    };

    private static readonly List<string> TimeSlots = new List<string>
    {
        "10:00 AM", "11:00 AM", "12:00 PM", "02:00 PM"
    };

    public class Appointment
    {
        public string PatientName { get; }
        public string Department { get; }
        public string Doctor { get; }
        public string TimeSlot { get; }
        public string Status { get; }

        public Appointment(string patientName, string department, string doctor, string timeSlot)
        {
            this.PatientName = patientName;
            this.Department = department;
            this.Doctor = doctor;
            this.TimeSlot = timeSlot;
            this.Status = "Confirmed";
        }

        public void DisplayTicket()
        {
            Console.WriteLine("\n--------------------------------------------------");
            Console.WriteLine("             APPOINTMENT TICKET");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"Patient:    {PatientName}");
            Console.WriteLine($"Department: {Department}");
            Console.WriteLine($"Doctor:     {Doctor}");
            Console.WriteLine($"Time:       {TimeSlot}");
            Console.WriteLine($"Status:     {Status}");
            Console.WriteLine("\nPlease arrive 15 mins before your slot.");
            Console.WriteLine("--------------------------------------------------");
        }
    }
    
    
    private static int GetValidatedChoice(string prompt, int maxChoice)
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
                Console.WriteLine("[Error] Invalid input. Please enter a valid number.");
            }
        }
    }

    public static void Main(string[] args)
    {
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine("          APPOINTMENT BOOKING SYSTEM");
        Console.WriteLine("--------------------------------------------------");

        Console.Write("Enter Patient Name: ");
        string patientName = Console.ReadLine().Trim();

        string selectedDepartment = null;
        string selectedDoctor = null;
        string selectedTime = null;

        {
            Console.WriteLine("\nSelect Department:");
            for (int i = 0; i < Departments.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Departments[i]}");
            }
            
            int choice = GetValidatedChoice("Enter Choice: ", Departments.Count);
            selectedDepartment = Departments[choice - 1];
        }

        int departmentIndex = Departments.IndexOf(selectedDepartment);
        List<string> departmentDoctors = Doctors[departmentIndex];
        {
            Console.WriteLine("\nSelect Doctor:");
            for (int i = 0; i < departmentDoctors.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {departmentDoctors[i]}");
            }

            int choice = GetValidatedChoice("Enter Choice: ", departmentDoctors.Count);
            selectedDoctor = departmentDoctors[choice - 1];
        }

        {
            Console.WriteLine("\nSelect Time Slot:");
            for (int i = 0; i < TimeSlots.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {TimeSlots[i]}");
            }

            int choice = GetValidatedChoice("Enter Choice: ", TimeSlots.Count);
            selectedTime = TimeSlots[choice - 1];
        }
        

        Console.WriteLine("\n[Booking Confirmed]");

        Appointment finalAppointment = new Appointment(
            patientName,
            selectedDepartment,
            selectedDoctor,
            selectedTime
        );

        finalAppointment.DisplayTicket();
    }
}