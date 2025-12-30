using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HandsOnExercise
{
    internal class WaitingList
    {

            const string QUEUE_EMPTY_MSG = "Queue is empty.";
            const string DUPLICATE_MSG = "Patient already in queue.";
            const string ADDED_MSG = "Patient added to queue.";
            const string TREATED_MSG = "Patient treated: ";

            static void Main(string[] args)
            {
                List<string> patients = new List<string>();
                string action;

                while (true)
                {
                    Console.WriteLine("\nEnter action (Add / Treat / Exit): ");
                    action = Console.ReadLine()?.Trim();

                    if (action.Equals("Add", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.Write("Enter patient name: ");
                        string name = Console.ReadLine()?.Trim();

                        if (!patients.Contains(name))
                        {
                            patients.Add(name);
                            Console.WriteLine(ADDED_MSG);
                        }
                        else
                        {
                            Console.WriteLine(DUPLICATE_MSG);
                        }
                    }
                    else if (action.Equals("Treat", StringComparison.OrdinalIgnoreCase))
                    {
                        if (patients.Count > 0)
                        {
                            string treatedPatient = patients[0];
                            patients.RemoveAt(0);
                            Console.WriteLine(TREATED_MSG + treatedPatient);
                        }
                        else
                        {
                            Console.WriteLine(QUEUE_EMPTY_MSG);
                        }
                    }
                    else if (action.Equals("Exit", StringComparison.OrdinalIgnoreCase))
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid action. Please enter Add, Treat, or Exit.");
                    }

                    Console.WriteLine("\nCurrent Queue:");
                    if (patients.Count == 0)
                    {
                        Console.WriteLine(QUEUE_EMPTY_MSG);
                    }
                    else
                    {
                        foreach (string patient in patients)
                        {
                            Console.WriteLine(patient);
                        }
                    }
                }
            }
        }
    }
