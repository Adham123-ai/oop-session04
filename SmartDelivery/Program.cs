using System;
using System.Globalization;

namespace SmartDelivery
{
    #region 8 - Main

    internal class Program
    {
        static void Main(string[] args)
        {
            // Makes decimal printing consistent (e.g. 4.75) on any PC language.
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");
            DeliveryCenter center = new DeliveryCenter();
            center.Driver = driver;

            // a. Create one StandardShipment.
            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3m, 80m, "Tahrir St", "Cairo");

            // b. Create one ExpressShipment.
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2m, 60m, 30m, "Nasr City St", "Cairo");

            // c. Create one InternationalShipment.
            InternationalShipment international = new InternationalShipment("SH003", "Television", 8m, 120m, "Germany", 100m, "Main St", "Berlin");

            // d. Add all shipments to the DeliveryCenter.
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // e. Print all shipment details.
            center.PrintAllShipments();
            Console.WriteLine("==========================================");

            // f. Print the tracking status of every shipment.
            Console.WriteLine("Tracking Status");
            center.PrintTrackingStatuses();
            Console.WriteLine("==========================================");

            // g. Print the insurance cost of every shipment.
            Console.WriteLine("Insurance");
            DeliveryReport.PrintInsurance(standard);
            DeliveryReport.PrintInsurance(express);
            DeliveryReport.PrintInsurance(international);
            Console.WriteLine("==========================================");

            // h. Store the shipments in an ITrackable[] array and print their tracking statuses.
            Console.WriteLine("ITrackable[]");
            ITrackable[] trackables = { standard, express, international };
            foreach (ITrackable item in trackables)
            {
                DeliveryReport.PrintShipment(item);
            }
            Console.WriteLine("==========================================");

            // i. Store the shipments in an IInsurable[] array and print their insurance values.
            Console.WriteLine("IInsurable[]");
            IInsurable[] insurables = { standard, express, international };
            foreach (IInsurable item in insurables)
            {
                Console.WriteLine($"Insurance value: {item.CalculateInsurance():F2} EGP");
            }
            Console.WriteLine("==========================================");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

            Assignment03Features(standard, express, international);
        }

        #region Assignment 03 features (kept and still working)

        static void Assignment03Features(StandardShipment standard, ExpressShipment express, InternationalShipment international)
        {
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Assignment 03 features");
            Console.WriteLine("==========================================");

            // DeliveryHelper (dynamic binding).
            Console.WriteLine("Printing Using DeliveryHelper...");
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine("==========================================");

            // Both versions of UpdateWeight().
            Console.WriteLine("Updating Weight...");
            Console.WriteLine($"Original Weight : {standard.Weight} KG");
            standard.UpdateWeight(5m);
            Console.WriteLine($"Updated Weight : {standard.Weight} KG");
            standard.UpdateWeight(5m, 0.5m);
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");
            Console.WriteLine("==========================================");

            // Shipment[] with mixed types.
            Console.WriteLine("Printing Using Shipment[]...");
            Shipment[] mixed = { standard, express, international };
            foreach (Shipment s in mixed)
            {
                Console.WriteLine();
                s.PrintShipment();
            }
            Console.WriteLine("==========================================");

            // Sealed class and sealed method.
            CompletedShipment completed = new CompletedShipment("SH004", "Books", 1m, 20m);
            completed.PrintShipment();
            Console.WriteLine();

            PriorityInternationalShipment priority =
                new PriorityInternationalShipment("SH005", "Medicine", 2m, 150m, "France", 50m);
            priority.GenerateCustomsReport();

            // class X : CompletedShipment { }                       // ERROR: sealed class cannot be inherited
            // class Y : PriorityInternationalShipment {
            //     public override void GenerateCustomsReport() { }  // ERROR: sealed method cannot be overridden
            // }
        }

        #endregion
    }

    #endregion
}
