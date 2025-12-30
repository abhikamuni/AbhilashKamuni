using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CaseStudys
{
    class PatientRecord
    {
        public string Name { get; set; }
        public string Department { get; set; }
        public decimal BillAmount { get; set; }
        public string Status { get; set; }
    }
    internal class Reports
    {

    static void Main()
    {
        List<PatientRecord> patientRecords = new List<PatientRecord>
        {
            new PatientRecord { Name = "John Doe", Department = "General", BillAmount = 500m, Status = "Discharged" },
            new PatientRecord { Name = "Jane Smith", Department = "Dental", BillAmount = 1200m, Status = "Admitted" },
            new PatientRecord { Name = "Bob Brown", Department = "General", BillAmount = 400m, Status = "Discharged" },
            new PatientRecord { Name = "Alice W.", Department = "Ortho", BillAmount = 2500m, Status = "Admitted" },
            new PatientRecord { Name = "Sam K.", Department = "Dental", BillAmount = 800m, Status = "Discharged" }
        };

        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine("       DAILY HOSPITAL ACTIVITY REPORT");
        Console.WriteLine("--------------------------------------------------");

        Console.WriteLine($"Date: {DateTime.Now.ToShortDateString()}\n");

        Console.WriteLine("Patient List:");
        foreach (var patient in patientRecords)
        {
            Console.WriteLine($"{patient.Name,-15} - {patient.Department,-10} - ${patient.BillAmount}");
        }

        Console.WriteLine("\n--------------------------------------------------");
        Console.WriteLine("SUMMARY STATISTICS");
        Console.WriteLine("--------------------------------------------------");

        int totalPatients = patientRecords.Count;
        decimal totalRevenue = patientRecords.Sum(p => p.BillAmount);

        var departmentTraffic = patientRecords
            .GroupBy(p => p.Department)
            .Select(g => new { Department = g.Key, Count = g.Count() });

        Console.WriteLine($"Total Patients Visited:  {totalPatients}");
        Console.WriteLine($"Total Revenue:           ${totalRevenue:0.00}");

        Console.WriteLine("\nTraffic by Department:");
        foreach (var dept in departmentTraffic)
        {
            Console.WriteLine($"- {dept.Department}: {dept.Count}");
        }

        Console.WriteLine("\nEnd of Report.");
        Console.WriteLine("--------------------------------------------------");
    }
}
