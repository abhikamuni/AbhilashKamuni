using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;


namespace AbhilashHealthcare
{
    internal class Billing
    {
        public static void Main(string[] args)
        {
            Dictionary<string, int> AvailabsleServices = new Dictionary<string, int>();
            int BaseConsultationFee = 500;
            float TotalAmount = 0;
            float FinalAmount = 0;
            float OptionalServicesAmount = 0;
            int DiscountAmount = 0;
            int InsuranceAmount = 0;
            AvailableServices.Add("Bed",100 );
            AvailableServices.Add("Blood",500);
            AvailableServices.Add("LadTest", 800);
            AvailableServices.Add("X-ray",300);
            AvailableServices.Add("CT",400);
            AvailableServices.Add("MRT", 600);
            AvailableServices.Add("Ultrasound", 450);
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("================================================");
            Console.WriteLine("            Billing Detailes                    ");
            Console.WriteLine("================================================");
            Console.WriteLine();
            Console.WriteLine();

            Console.Write("Enter the patient Details : ");
            string name = Console.ReadLine();

            Console.WriteLine();

            Console.WriteLine("Did patient take Additianal Services(Y/N) :");
            string valid = Console.ReadLine();
            Console.WriteLine();
            if (valid.Equals("Y") || valid.Equals("y")
            {
                Console.WriteLine("Select the Services taken by Pacient");
                Console.WriteLine("1. Bed");
                Console.WriteLine("2. Blood");
                Console.WriteLine("3. LabTest");
                Console.WriteLine("4. X-ray");
                Console.WriteLine("5. CT");
                Console.WriteLine("6. MRT");
                Console.WriteLine("7. Ultrasound");
                Console.WriteLine("Eg: 1,2,3.... etc (saparet it with comma )");
                Console.WriteLine();

                string OptionalService = Console.ReadLine();

            }

        }

    }
}



