using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalInheritanceDemo
{
    // Patient inherits from Person: A Patient IS-A Person with extra features
    internal class Patient : Person
    {
        // Patient-specific property
        public string Symptom { get; set; }



        // Constructor: Calls base constructor + adds patient-specific info
        public Patient(string name, int age, string symptom) : base(name, age)
        {
            Symptom = symptom;
        }

        // Override Introduce: Adds patient-specific details (polymorphism)
        public override void Introduce()
        {
            base.Introduce();  // Reuse base method
            Console.WriteLine($"I'm here because of {Symptom}.");
        }

        // Patient-specific method: Simulates real-world check-in
        public void CheckIn()
        {
            Console.WriteLine($"{Name} has checked in for treatment.");
        }
    }

}
