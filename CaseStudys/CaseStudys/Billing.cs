using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CaseStudys
{

    class Bill
    {
        public decimal BaseAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal NetAmount { get; set; }
    }

        internal class Billing
    {
    const decimal CONSULTATION_FEE = 500m;
    const decimal BLOOD_TEST_FEE = 200m;
    const decimal XRAY_FEE = 1000m;
    const decimal ADMISSION_FEE = 2000m;
    const decimal TAX_RATE = 0.05m;

    static void Main()
    {
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine("       HOSPITAL BILLING CALCULATOR");
        Console.WriteLine("--------------------------------------------------");

        Console.Write("Patient Name: ");
        string name = Console.ReadLine();

        int age;
        while (true)
        {
            try
            {
                Console.Write("Patient Age: ");
                age = int.Parse(Console.ReadLine());
                if (age > 0 && age < 120)
                    break;
                Console.WriteLine("Error: Invalid age.");
            }
            catch
            {
                Console.WriteLine("Error: Please enter a valid number.");
            }
        }

        decimal consultationTotal = 0m;
        decimal serviceTotal = 0m;

        while (true)
        {
            Console.WriteLine("\nAdd Services:");
            Console.WriteLine("1. Consultation (500)");
            Console.WriteLine("2. Blood Test (200)");
            Console.WriteLine("3. X-Ray (1000)");
            Console.WriteLine("4. Done");
            Console.Write("Choice: ");

            string input = Console.ReadLine();

            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("Error: Invalid choice.");
                continue;
            }

            if (choice == 4)
                break;

            switch (choice)
            {
                case 1:
                    consultationTotal += CONSULTATION_FEE;
                    Console.WriteLine("[Added Consultation]");
                    break;
                case 2:
                    serviceTotal += BLOOD_TEST_FEE;
                    Console.WriteLine("[Added Blood Test]");
                    break;
                case 3:
                    serviceTotal += XRAY_FEE;
                    Console.WriteLine("[Added X-Ray]");
                    break;
                default:
                    Console.WriteLine("Error: Invalid service option.");
                    break;
            }
        }

        Console.WriteLine("\n[Calculating Bill...]\n");

        Bill bill = new Bill();
        bill.BaseAmount = consultationTotal + serviceTotal;

        if (age > 60)
            bill.DiscountAmount = bill.BaseAmount * 0.20m;
        else if (age < 10)
            bill.DiscountAmount = consultationTotal * 0.50m;
        else
            bill.DiscountAmount = 0m;

        decimal discountedAmount = bill.BaseAmount - bill.DiscountAmount;
        bill.TaxAmount = discountedAmount * TAX_RATE;
        bill.NetAmount = discountedAmount + bill.TaxAmount;

        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine("            FINAL BILL INVOICE");
        Console.WriteLine("--------------------------------------------------");

        string category = age > 60 ? "Senior Citizen" : age < 10 ? "Child" : "Regular";
        Console.WriteLine($"Patient: {name} ({category})\n");

        Console.WriteLine($"Base Amount:      {bill.BaseAmount:0.00}");
        Console.WriteLine($"Discount:        -{bill.DiscountAmount:0.00}");
        Console.WriteLine($"Tax (5%):         +{bill.TaxAmount:0.00}\n");

        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine($"TOTAL PAYABLE:    {bill.NetAmount:0.00}");
        Console.WriteLine("--------------------------------------------------");
    }
}
