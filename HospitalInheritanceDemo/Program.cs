using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace HospitalInheritanceDemo
{
    

    internal class Program
    {
        static void Main(string[] args)
        {
            // Create objects: Real-world instantiation
            Patient patient = new Patient("Alice Johnson", 30, "headache");
            Doctor doctor = new Doctor("Dr. Sarah Lee", 45, "Neurology");

            // Basic functionality: Introductions (polymorphism in action)
            patient.Introduce();
            doctor.Introduce();

            // Real-world interactions
            patient.CheckIn();
            doctor.Consult(patient);

            // Polymorphism demonstration: Treat as List<Person> but get specific behaviors
            List<Person> hospitalPeople = new List<Person> { patient, doctor };
            Console.WriteLine("\nHospital Introductions:");
            foreach (Person person in hospitalPeople)
            {
                person.Introduce();  // Calls Patient or Doctor version automatically
            }
        }
    }

}
