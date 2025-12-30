using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CaseStudys
{
    class Patient
    {
        public string PatientID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string PhoneNumber { get; set; }
        public string City { get; set; }
    }

    internal class PatientRegistration
    {
        static void Main()
        {
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("       HOSPITAL PATIENT REGISTRATION SYSTEM");
            Console.WriteLine("--------------------------------------------------\n");

            Patient patient = new Patient();


            while (true)
            {
                Console.Write("Enter Patient Name: ");
                patient.Name = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(patient.Name))
                    break;

                Console.WriteLine("Error: Name cannot be empty.");
            }

            while (true)
            {
                try
                {
                    Console.Write("Enter Age: ");
                    int age = int.Parse(Console.ReadLine());

                    if (age > 0 && age < 120)
                    {
                        patient.Age = age;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Error: Age must be between 1 and 119.");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Please enter a valid numeric age.");
                }
            }

            Console.Write("Enter Gender (Male/Female/Other): ");
            patient.Gender = Console.ReadLine();

            while (true)
            {
                Console.Write("Enter Phone Number: ");
                patient.PhoneNumber = Console.ReadLine();

                if (patient.PhoneNumber.Length == 10 && long.TryParse(patient.PhoneNumber, out _))
                    break;

                Console.WriteLine("Error: Phone number must be exactly 10 digits.");
            }


            Console.Write("Enter City: ");
            patient.City = Console.ReadLine();

            patient.PatientID = "PAT-2025-001";
            Console.WriteLine("\n[Registration Complete]\n");

            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("            PATIENT REGISTRATION SLIP");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"Date: {DateTime.Now.ToShortDateString()}\n");

            Console.WriteLine($"Patient ID: {patient.PatientID}");
            Console.WriteLine($"Name:       {patient.Name}");
            Console.WriteLine($"Age:        {patient.Age} years");
            Console.WriteLine($"Gender:     {patient.Gender}");
            Console.WriteLine($"Contact:    {patient.PhoneNumber}");
            Console.WriteLine($"Location:   {patient.City}\n");

            Console.WriteLine("Instructions:");
            Console.WriteLine("Please proceed to the waiting area.");
            Console.WriteLine("--------------------------------------------------");
        }
    }
}
