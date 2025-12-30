

using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace EHRConsoleApp
{
    class Program
    {
        // Connection string to connect to your local SQL Server database
        // Change (local) to your server name if needed (e.g., localhost\SQLEXPRESS)
        private static readonly string ConnectionString =
            "Server=(local);Database=EHR;Trusted_Connection=True;TrustServerCertificate=True;";

        static void Main(string[] args)
        {
            // Show welcome message
            Console.WriteLine("Welcome to EHR Console App");
            Console.WriteLine("============================\n");

            // Keep showing menu until user exits
            while (true)
            {
                Console.WriteLine("Menu:");
                Console.WriteLine("1. View All Active Patients");
                Console.WriteLine("2. Exit");
                Console.Write("\nEnter your choice (1-2): ");

                // Read user's choice
                string choice = Console.ReadLine()?.Trim();

                if (choice == "1")
                {
                    DisplayActivePatients();
                }
                else if (choice == "2")
                {
                    Console.WriteLine("\nGoodbye!");
                    break;  // Exit the loop and end program
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please enter 1 or 2.\n");
                }

                // Pause so user can read the output
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();  // Clear screen for next menu
            }
        }

        // Method to call the stored procedure and display active patients
        static void DisplayActivePatients()
        {
            Console.WriteLine("\nAll Active Patients:\n");

            try
            {
                // Create connection to database
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    // Open the connection
                    connection.Open();

                    // Create command to run the stored procedure
                    using (SqlCommand command = new SqlCommand("Healthcare.GetAllActivePatients", connection))
                    {
                        // Tell SQL Server this is a stored procedure
                        command.CommandType = CommandType.StoredProcedure;

                        // Execute and get the results
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            // Check if any rows were returned
                            if (!reader.HasRows)
                            {
                                Console.WriteLine("No active patients found.");
                                return;
                            }

                            int rowCount = 0;  // Count how many patients we display
                            

                            // Read each row from the result
                            while (reader.Read())
                            
                            {
                                if (rowCount == 5)
                                {
                                    Console.WriteLine("... More records exist but are not displayed ...");
                                    String continuePrompt = "";
                                    break;
                                }
                                // Get values from the columns returned by the stored procedure
                                /*
                                reader.GetOrdinal("PatientID") finds the position (index) of the column named "PatientID" in the result set returned
                                by the stored procedure.It is used so you can safely read the value from that column using reader.GetInt32(...) or similar,
                                without hard-coding the column number.
                                 */
                                int patientId = reader.GetInt32(reader.GetOrdinal("PatientID"));
                                string fullName = reader.GetString(reader.GetOrdinal("FullName"));
                                DateTime dob = reader.GetDateTime(reader.GetOrdinal("DateOfBirth"));
                                string gender = reader.IsDBNull(reader.GetOrdinal("Gender")) ? "N/A" : reader.GetString(reader.GetOrdinal("Gender"));
                                string bloodType = reader.IsDBNull(reader.GetOrdinal("BloodType")) ? "N/A" : reader.GetString(reader.GetOrdinal("BloodType"));

                                // Display patient info
                                Console.WriteLine($"ID: {patientId}");
                                Console.WriteLine($"Name: {fullName}");
                                Console.WriteLine($"DOB: {dob:yyyy-MM-dd}");
                                Console.WriteLine($"Gender: {gender}");
                                Console.WriteLine($"Blood Type: {bloodType}");
                                Console.WriteLine("-----------------------------");
                                
                                rowCount++;
                            }

                            // Show total count
                            Console.WriteLine($"\nTotal active patients: {rowCount}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Show error if connection or query fails
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}