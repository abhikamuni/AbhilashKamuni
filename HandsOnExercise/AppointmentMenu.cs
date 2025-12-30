using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HandsOnExercise
{
    internal class AppointmentMenu
    {

        public static void Main(string[] args)
        {
            String[]? Booking = {"Empty","Empty","Empty","Empty","Empty","Empty","Empty","Empty"};
            while (true)
                Console.WriteLine("Appointment Menu");
                Console.WriteLine("1. Book Appointment");
                Console.WriteLine("2. Cancle Appointment");
                Console.WriteLine("3. View Appointments");
                Console.WriteLine("4. Exit");
                Console.Write("Select an option: ");
                String? choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    Console.Write("Enter Slot Number (1-8): ");
                    int slot = int.Parse(Console.ReadLine());
                    if (slot < 1 || slot > 8)
                    {
                        Console.WriteLine("Invalid Slot Number. Please choose between 1 and 8.");
                    }
                    else if (Booking[slot - 1] != "Empty")
                    {
                        Console.WriteLine("Slot already booked. Please choose another slot.");
                    }
                    else
                    {
                        Console.Write("Enter Your Name: ");
                        String? name = Console.ReadLine();
                        Booking[slot - 1] = name;
                        Console.WriteLine($"Appointment booked for {name} at slot {slot}.");
                    }
                    break;
                case "2":
                    Console.Write("Enter Slot Number to Cancle (1-8): ");
                    int cancleSlot = int.Parse(Console.ReadLine());
                    if (cancleSlot < 1 || cancleSlot > 8)
                    {
                        Console.WriteLine("Invalid Slot Number. Please choose between 1 and 8.");
                    }
                    else if (Booking[cancleSlot - 1] == "Empty")
                    {
                        Console.WriteLine("Slot is already empty.");
                    }
                    else
                    {
                        Booking[cancleSlot - 1] = "Empty";
                        Console.WriteLine($"Appointment at slot {cancleSlot} has been cancelled.");
                    }
                    break;
                case "3":
                    Console.WriteLine("Current Appointments:");
                    for (int i = 0; i < Booking.Length; i++)
                    {
                        Console.WriteLine($"Slot {i + 1}: {Booking[i]}");
                    }
                    break;
                case "4":
                    Console.WriteLine("Exiting Appointment Menu.");
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please select a valid option.");
                    break;
            }

             
        }
    }
}
