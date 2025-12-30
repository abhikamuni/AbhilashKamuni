
using System;
namespace HospitalInheritanceDemo
{
    // Base class representing any person in the hospital system
    internal class Person
    {
        // Protected fields: Accessible to subclasses for extension
        protected string Name { get; set; }
        protected int Age { get; set; }

        // Constructor: Ensures every person has basic info
        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        // Virtual method: Can be overridden by subclasses for specific behavior
        public virtual void Introduce()
        {
            Console.WriteLine($"Hi, I'm {Name}, {Age} years old.");
        }
    }
}