using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalInheritanceDemo
{
    // Doctor inherits from Person: A Doctor IS-A Person with expertise
    internal class Doctor : Person
    {
        // Doctor-specific property
        public string Specialty { get; set; }

        // Constructor: Calls base + adds doctor-specific info
        public Doctor(string name, int age, string specialty) : base(name, age)
        {
            Specialty = specialty;
        }

        // Override Introduce: Custom for doctors (polymorphism)
        public override void Introduce()
        {
            base.Introduce();  // Reuse base
            Console.WriteLine($"I'm a specialist in {Specialty}.");
        }

        // Doctor-specific method: Simulates consultation (real-world functionality)
        public void Consult(Patient patient)
        {
            Console.WriteLine($"{Name} is consulting {patient.Name} for {patient.Symptom}. Advice: Rest and medication.");
        }
    }

}
