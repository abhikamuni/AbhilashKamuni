using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Microsoft.IdentityModel.Tokens;


namespace GetAllActivePatient
{
    internal class PatientPagination
    {
        private static readonly string ConnectionString =
                   "Server=(local);Database=EHR;Trusted_Connection=True;TrustServerCertificate=True;";

        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to EHR Console App");
            Console.WriteLine("============================\n");
            
            //private const string FilePath = "LastActivePatients.txt" ;

            while (true)
            {
                Console.WriteLine("Menu:");
                Console.WriteLine("1. View Active Patients (5 at a time)");
                Console.WriteLine("2. Exit");
                Console.Write("\nEnter your choice (1-2): ");

                string choice = Console.ReadLine()?.Trim();

                if (choice == "1")
                {
                    DisplayActivePatientsPaged();
                }
                else if (choice == "2")
                {
                    Console.WriteLine("\nGoodbye!");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        static void DisplayActivePatientsPaged()
        {
            int pageNumber = 1;
            const int pageSize = 5;

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Active Patients — Page {pageNumber}\n");

                bool hasData = false;

                try
                {
                    using (SqlConnection connection = new SqlConnection(ConnectionString))
                    {
                        connection.Open();

                        using (SqlCommand command =
                               new SqlCommand("Healthcare.GetAllActivePatientsOffsetFetch", connection))
                        {
                            command.CommandType = CommandType.StoredProcedure;

                            command.Parameters.AddWithValue("@PageNumber", pageNumber);
                            command.Parameters.AddWithValue("@PageSize", pageSize);

                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    hasData = true;

                                    int patientId =
                                        reader.GetInt32(reader.GetOrdinal("PatientID"));
                                    string fullName =
                                        reader.GetString(reader.GetOrdinal("FullName"));
                                    DateTime dob =
                                        reader.GetDateTime(reader.GetOrdinal("DateOfBirth"));
                                    string gender =
                                        reader.IsDBNull(reader.GetOrdinal("Gender"))
                                            ? "N/A"
                                            : reader.GetString(reader.GetOrdinal("Gender"));
                                    string bloodType =
                                        reader.IsDBNull(reader.GetOrdinal("BloodType"))
                                            ? "N/A"
                                            : reader.GetString(reader.GetOrdinal("BloodType"));

                                    Console.WriteLine($"ID       : {patientId}");
                                    Console.WriteLine($"Name     : {fullName}");
                                    Console.WriteLine($"DOB      : {dob:yyyy-MM-dd}");
                                    Console.WriteLine($"Gender   : {gender}");
                                    Console.WriteLine($"Blood    : {bloodType}");
                                    Console.WriteLine("-----------------------------");
                                }
                            }
                        }
                    }

                    if (!hasData)
                    {
                        Console.WriteLine("No more records.");
                        Console.WriteLine("\nPress any key to return to menu...");
                        Console.ReadKey();
                        break;
                    }

                    Console.WriteLine("\nOptions:");
                    Console.WriteLine("N - Next 5 records");
                    Console.WriteLine("B - Back to last 5 records");
                    Console.WriteLine("Any specific page :");
                    Console.Write("Choice: ");

                    string nav = Console.ReadLine()?.Trim().ToUpper();

                    if (nav == "N")
                    {
                        pageNumber++;
                    }
                    else if (nav == "B")
                    {
                        pageNumber--;
                        if (pageNumber < 1)
                        {
                            Console.WriteLine("Already at the first page.");
                            pageNumber = 1;
                            
                        }
                    }
                    else if (int.TryParse(nav, out int specificPage) && specificPage > 0 )
                    {
                        pageNumber = specificPage;
                    }
                    else
                    {
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    Console.ReadKey();
                    break;
                }
            }
        }

    }
}
