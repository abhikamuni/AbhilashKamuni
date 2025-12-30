using System;

namespace AppointmentMent
{
    class Program
    {
        public static void Main(string[] args)
        {
            string?[] slots = new string?[8]; // Nullable strings to avoid warnings

            while (true)
            {
                Console.WriteLine("-------------------------------");
                Console.WriteLine("         Slot Booking ");
                Console.WriteLine("-------------------------------\n");

                Console.WriteLine("Select your service from below options\n");
                Console.WriteLine("1. Booking Slot");
                Console.WriteLine("2. Cancel Slot");
                Console.WriteLine("3. Display All Bookings");
                Console.WriteLine("4. Exit");

                string ch = Console.ReadLine() ?? "";
                if (!int.TryParse(ch, out int choice))
                {
                    Console.WriteLine("Invalid input! Please enter a number between 1 and 4.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        BookingSlot(slots);
                        break;
                    case 2:
                        CancelSlot(slots);
                        break;
                    case 3:
                        DisplayAll(slots);
                        break;
                    case 4:
                        Console.WriteLine("Bye....");
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Please select the right option between 1 to 4....");
                        break;
                }
            }
        }

        private static void BookingSlot(string?[] slots_a)
        {
            while (true)
            {
                Console.WriteLine("Please select your slot: \n 1. 10am\n 2. 11am\n 3. 12pm \n 4. 1pm \n 5. 2pm\n 6. 3pm\n 7. 4pm\n 8. 5pm");
                Console.Write("Enter your option (1-8): ");

                if (!int.TryParse(Console.ReadLine(), out int num) || num < 1 || num > 8)
                {
                    Console.WriteLine("Invalid slot number! Try again.");
                    continue;
                }

                if (string.IsNullOrEmpty(slots_a[num - 1]))
                {
                    Console.Write("Enter the Patient Name: ");
                    string? name = Console.ReadLine();
                    slots_a[num - 1] = name;
                    Console.WriteLine("[Appointment booked successfully :)]");
                    break;
                }
                else
                {
                    Console.WriteLine("Appointment for this slot already booked. Please choose another slot.");
                }
            }
        }

        private static void CancelSlot(string?[] slots_c)
        {
            Console.Write("Please enter the slot number to cancel (1-8): ");
            if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > 8)
            {
                Console.WriteLine("Invalid slot number!");
                return;
            }

            if (!string.IsNullOrEmpty(slots_c[index - 1]))
            {
                slots_c[index - 1] = null;
                Console.WriteLine("Canceled successfully.");
            }
            else
            {
                Console.WriteLine("Slot is already empty.");
            }
        }

        private static void DisplayAll(string?[] slots)
        {
            Console.WriteLine("\nPatients who booked the slots:");
            for (int i = 0; i < slots.Length; i++)
            {
                string displayName = string.IsNullOrEmpty(slots[i]) ? "Empty" : slots[i]!;
                Console.WriteLine($"{i + 1}. {displayName}");
            }
        }
    }
}
