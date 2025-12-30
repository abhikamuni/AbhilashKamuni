using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HandsOnExercise
{
    internal class AvailabilityTracker
    {
        public static void Main(string[] args)
        {
            String[] Docters = { "A", "B", "C" };
            List<string> A = new List<string>();
            List<string> B = new List<string>();
            List<string> C = new List<string>();
            while (true)
            {
                Console.WriteLine("Select the Options:");
                Console.WriteLine("1. Assign patient\n2. Display for a doctor\n3. Clear a doctor's list\n4. exit");
                string choice = Console.ReadLine();
                int choice2 = int.Parse(choice);
                switch (choice2) {
                    case 1:
                        Console.WriteLine("Select the Docter for appointment \n1. A\n2. B\n3. C");
                        string doc = Console.ReadLine();

                        if (doc == "1" || doc == "a" || doc == "A")
                        {
                            if (A.Count < 5) {
                                Console.WriteLine("Enter Patient Name :");
                                string name = Console.ReadLine();
                                A.Add(name);
                            }
                            else { Console.WriteLine("Docter not Available"); }
                        }
                        else if (doc == "2" || doc == "b" || doc == "B")
                        {
                            if (B.Count < 5)
                            {
                                Console.WriteLine("Enter Patient Name :");
                                string name = Console.ReadLine();
                                B.Add(name);
                            }
                            else { Console.WriteLine("Docter not Available"); }
                        }
                        else if (doc == "3" || doc == "C" || doc == "c")
                        {
                            if (C.Count < 5)
                            {
                                Console.WriteLine("Enter Patient Name :");
                                string name = Console.ReadLine();
                                C.Add(name);
                            }
                            else { Console.WriteLine("Docter not Available"); }

                        }
                        else
                        {
                            Console.WriteLine("you entered the  wrong option");
                        }
                        break;
                    case 2:
                        Console.WriteLine("Select the Docter for patient list \n1. A\n2. B\n3. C");
                        string doc1 = Console.ReadLine();
                        if (doc1 == "1" || doc1 == "a" || doc1 == "A")
                        {
                            foreach (var item in A)
                            {
                                Console.WriteLine(item);
                            }
                        }
                        else if (doc1 == "2" || doc1 == "b" || doc1 == "B")
                        {
                            foreach (var item in B)
                            {
                                Console.WriteLine(item);
                            }

                        }
                        else if (doc1 == "3" || doc1 == "C" || doc1 == "c")
                        {
                            foreach (var item in C)
                            {
                                Console.WriteLine(item);
                            }

                        }
                        else
                        {
                            Console.WriteLine("you entered the  wrong option");
                        }

                        break;

                    case 3:
                        Console.WriteLine("Select the Docter to clear patient list \n1. A\n2. B\n3. C");
                        string doc2 = Console.ReadLine();
                        if(doc2 == "1" || doc2 == "a" || doc2 == "A") { A.Clear(); }
                        else if (doc2 == "2" || doc2 == "b" || doc2 == "B") { B.Clear(); }
                        else if (doc2 == "3" || doc2 == "C" || doc2 == "c") { C.Clear(); }
                        else { Console.WriteLine("You entered the wrong choice"); }
                        break;
                    case 4:
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Please enter the valid choice");
                        break;
                     
                }

            }
        }
    }
}
