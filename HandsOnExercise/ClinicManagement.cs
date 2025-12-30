using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {

        int[] capacities = { 10, 8, 12, 6 };       
        int[] roomCounts = { 0, 0, 0, 0 };       
        List<string> waiting = new List<string>(); 

        List<string> appNames = new List<string>();
        List<DateTime> appDates = new List<DateTime>();
        List<int> appRooms = new List<int>();

      


        while (true)
        {
            Console.WriteLine("\n1.Add 2.Book 3.Show Waiting 4.Search 5.Remove 6.Exit");
            Console.Write("Choose: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": 
                    Console.Write("Name: ");
                    string name = Console.ReadLine();
                    if (!waiting.Contains(name) && !appNames.Contains(name))
                    {
                        waiting.Add(name);
                        Console.WriteLine("Added.");
                    }
                    else Console.WriteLine("Duplicate name.");
                    break;

                case "2":
                    Console.Write("Name to book: ");
                    string pName = Console.ReadLine();

                    if (waiting.Contains(pName))
                    {
                        Console.Write("Room (1-4): ");
                        int r = int.Parse(Console.ReadLine());
                        int index = r - 1; 
                        if (r >= 1 && r <= 4 && roomCounts[index] < capacities[index])
                        {
                            Console.Write("Date (yyyy-mm-dd): ");
                            DateTime dt = DateTime.Parse(Console.ReadLine());

                           
                            waiting.Remove(pName);
                            appNames.Add(pName);
                            appDates.Add(dt);
                            appRooms.Add(r);
                            roomCounts[index]++;

                            Console.WriteLine("Booked successfully.");
                        }
                        else Console.WriteLine("Room full or invalid.");
                    }
                    else Console.WriteLine("Patient not in waiting list.");
                    break;

                case "3": 
                    Console.WriteLine("--- Waiting List ---");
                    foreach (string s in waiting)
                    {
                        Console.WriteLine(s);
                    }
                    break;

                case "4": 
                    Console.Write("Search Name: ");
                    string search = Console.ReadLine();
                    
                    for (int i = 0; i < appNames.Count; i++)
                    {
                        if (appNames[i] == search)
                        {
                            Console.WriteLine($"Found: Room {appRooms[i]} at {appDates[i]}");
                        }
                    }
                    break;

                case "5":
                    Console.Write("Remove Name: ");
                    string rem = Console.ReadLine();
                    for (int i = 0; i < appNames.Count; i++)
                    {
                        if (appNames[i] == rem)
                        {
                            int r = appRooms[i];
                            roomCounts[r - 1]--;

                            appNames.RemoveAt(i);
                            appDates.RemoveAt(i);
                            appRooms.RemoveAt(i);
                            Console.WriteLine("Removed.");
                            break; 
                        }
                    }
                    break;

                case "6":
                    return;
            }
        }
    }
}