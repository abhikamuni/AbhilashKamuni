
using System;
using System.Security.Cryptography;
public class InvalidAgeException : Exception
{
    public InvalidAgeException(string message) : base(message) { }

}



class Patient
{
    //public int PatientID{get; set;}

    public string Name { get; set; }
    public int Age { get; set; }
    public String Gender{get; set;}
    public long PhoneNumber{get; set;}
    public String City{get;set;}
}



class Program
{
    static void Main(string[] args)
    {
                Console.WriteLine();
                Console.WriteLine();

        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine("  === Hospital Patient Registration System ===");
        Console.WriteLine("--------------------------------------------------");
        // Collect patient name
        Console.Write("Enter patient name: ");
        string name = Console.ReadLine();

        
        

        int age = Program.EnterAge();

        Console.Write("Enter Gender (Male//Female//Other): ");
        string gender = Console.ReadLine();

        Console.Write("Enter Phone Number: ");
        String Sphone  = Console.ReadLine();
        long phonenumber = Convert.ToInt64(Sphone);

        Console.Write("Enter the City: ");
        string city = Console.ReadLine();


        Patient patient = new Patient
        {
            Name = name,
            Age = age,
            Gender = gender,
            PhoneNumber= phonenumber,
            City = city
           
        };

        // Display registered patient summary

Console.WriteLine();
Console.WriteLine();
   
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine("PATIENT REGISTRATION SLIP");
        Console.WriteLine("--------------------------------------------------");

        Console.WriteLine("Date: "+DateTime.Now);
        Console.WriteLine("Patient ID: 001");
        Console.WriteLine("Name:       " + patient.Name);
        Console.WriteLine("Age:        " + patient.Age);
        Console.WriteLine("Gender :    " + patient.Gender);
        Console.WriteLine("Contact Number :" + patient.PhoneNumber);
        Console.WriteLine("City:        "+patient.City);
        Console.WriteLine("\nPress ENTER to exit.");
        Console.ReadLine();
    }



static int EnterAge()
    {
       int age = 0;
        bool isValidAge = false;

        do
        {
            try
            {
                Console.Write("Please enter your age: ");
                string input = Console.ReadLine();

                // First, check if the input is a valid integer
                if (!int.TryParse(input, out age))
                {
                    throw new FormatException("Invalid input. Please enter a valid number.");
                }

                // Then, check if the age is within a valid range (e.g., 1 to 120)
                if (age < 1 || age > 120)
                {
                    throw new InvalidAgeException("Age must be between 1 and 120.");
                }

                isValidAge = true;

            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine("Please try again.\n");
            }
            catch (InvalidAgeException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine("Please try again.\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
                Console.WriteLine("Please try again.\n");
            }
        } while (!isValidAge);
        return age;
    }

}

