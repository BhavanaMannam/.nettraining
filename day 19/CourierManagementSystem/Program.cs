using System;
using System.IO;
using Microsoft.CSharp.RuntimeBinder;
using CourierManagement.Models;
using CourierManagement.Interfaces;
using CourierManagement.Services;
using CourierManagement.Exceptions;
using CourierManagement.Utilities;

namespace CourierManagementSystem
{
    internal class Program
    {
        private static readonly ShipmentService _shipmentService = new ShipmentService();
        private static readonly DeliveryService _deliveryService = new DeliveryService();

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                DisplayMenu();
                int choice = InputHelper.ReadInt("Enter your choice: ");
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case 1:
                            RegisterCustomerFlow();
                            break;
                        case 2:
                            BookShipmentFlow("Domestic");
                            break;
                        case 3:
                            BookShipmentFlow("International");
                            break;
                        case 4:
                            BookShipmentFlow("Express");
                            break;
                        case 5:
                            DisplayAllShipmentsFlow();
                            break;
                        case 6:
                            TrackShipmentFlow();
                            break;
                        case 7:
                            CalculateDeliveryChargesDemo();
                            break;
                        case 8:
                            CalculatePackageDimensionsDemo();
                            break;
                        case 9:
                            UpdateDeliveryStatusFlow();
                            break;
                        case 10:
                            CancelShipmentFlow();
                            break;
                        case 11:
                            DisplayStatisticsFlow();
                            break;
                        case 12:
                            running = false;
                            Console.WriteLine("Exiting Courier and Logistics System. Goodbye!");
                            break;
                        case 99:
                            RunExceptionAndModernTypesShowcase();
                            break;
                        default:
                            Console.WriteLine("Invalid choice. Please select an option between 1 and 12 (or 99 for Concepts Showcase).");
                            break;
                    }
                }
                catch (DeliveryLimitExceededException ex)
                {
                    Console.WriteLine();
                    Console.WriteLine($"Exception: {nameof(DeliveryLimitExceededException)}");
                    Console.WriteLine($"Message: {ex.Message}");
                }
                catch (ShipmentNotFoundException ex)
                {
                    Console.WriteLine();
                    Console.WriteLine($"Exception: {nameof(ShipmentNotFoundException)}");
                    Console.WriteLine($"Message: {ex.Message}");
                }
                catch (InvalidDestinationException ex)
                {
                    Console.WriteLine();
                    Console.WriteLine($"Exception: {nameof(InvalidDestinationException)}");
                    Console.WriteLine($"Message: {ex.Message}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine();
                    Console.WriteLine($"Argument Error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine();
                    Console.WriteLine($"Unexpected Error: {ex.Message}");
                }
                finally
                {
                    if (running)
                    {
                        Console.WriteLine();
                        Console.WriteLine("[Operation completed.]");
                        Console.WriteLine();
                    }
                }
            }
        }

        private static void DisplayMenu()
        {
            Console.WriteLine("========================================");
            Console.WriteLine("     COURIER AND LOGISTICS SYSTEM");
            Console.WriteLine("========================================");
            Console.WriteLine();
            Console.WriteLine("1. Register Customer");
            Console.WriteLine("2. Book Domestic Shipment");
            Console.WriteLine("3. Book International Shipment");
            Console.WriteLine("4. Book Express Shipment");
            Console.WriteLine("5. Display All Shipments");
            Console.WriteLine("6. Track Shipment");
            Console.WriteLine("7. Calculate Delivery Charges");
            Console.WriteLine("8. Calculate Package Dimensions");
            Console.WriteLine("9. Update Delivery Status");
            Console.WriteLine("10. Cancel Shipment");
            Console.WriteLine("11. Display Shipment Statistics");
            Console.WriteLine("12. Exit");
            Console.WriteLine("(99. Run Modern C# Types & Exception Handling Showcase)");
            Console.WriteLine();
        }

        private static void RegisterCustomerFlow()
        {
            Console.WriteLine("--- Register New Customer ---");
            string id = InputHelper.ReadNonEmptyString("Enter Customer ID: ");
            string name = InputHelper.ReadNonEmptyString("Enter Customer Name: ");
            string email = InputHelper.ReadNonEmptyString("Enter Email: ");
            string phone = InputHelper.ReadNonEmptyString("Enter Phone Number: ");
            string address = InputHelper.ReadNonEmptyString("Enter Address: ");

            Customer newCustomer = new Customer(id, name, email, phone, address);
            _shipmentService.RegisterCustomer(newCustomer);

            Console.WriteLine();
            Console.WriteLine($"Customer Registered: {newCustomer}");
        }

        private static void BookShipmentFlow(string type)
        {
            Console.WriteLine($"--- Book {type} Shipment ---");

            string sender = InputHelper.ReadNonEmptyString("Enter Sender Name: ");
            string receiver = InputHelper.ReadNonEmptyString("Enter Receiver Name: ");
            string source = InputHelper.ReadNonEmptyString("Enter Source City: ");

            string destination;
            while (true)
            {
                try
                {
                    destination = InputHelper.ReadNonEmptyString("Enter Destination City: ");
                    if (string.Equals(source.Trim(), destination.Trim(), StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDestinationException();
                    break;
                }
                catch (InvalidDestinationException ex)
                {
                    Console.WriteLine();
                    Console.WriteLine($"Exception: {nameof(InvalidDestinationException)}");
                    Console.WriteLine($"Message: {ex.Message}");
                    Console.WriteLine();
                }
            }

            double weight;
            while (true)
            {
                try
                {
                    weight = InputHelper.ReadDouble("Enter Package Weight (kg): ");
                    if (weight <= 0 || weight > 50)
                        throw new InvalidWeightException();
                    break;
                }
                catch (InvalidWeightException ex)
                {
                    Console.WriteLine();
                    Console.WriteLine($"Exception: {nameof(InvalidWeightException)}");
                    Console.WriteLine($"Message: {ex.Message}");
                    Console.WriteLine();
                    Console.WriteLine("Please enter a valid package weight.");
                    Console.WriteLine();
                }
            }

            double length = InputHelper.ReadDouble("Enter Package Length (cm): ");
            double width = InputHelper.ReadDouble("Enter Package Width (cm): ");
            double height = InputHelper.ReadDouble("Enter Package Height (cm): ");
            PackageDimensions dimensions = new PackageDimensions(length, width, height);

            string shipmentId = _shipmentService.GenerateShipmentId();
            Shipment shipment;
            decimal insuranceCharge = 0m;
            decimal customsCharge = 0m;

            if (type == "Domestic")
            {
                double distance = InputHelper.ReadDouble("Enter Distance (km): ");
                string state = InputHelper.ReadNonEmptyString("Enter Destination State: ");
                shipment = new DomesticShipment(shipmentId, sender, receiver, source, destination, weight, dimensions, distance, state);
            }
            else if (type == "Express")
            {
                double distance = InputHelper.ReadDouble("Enter Distance (km): ");
                string state = InputHelper.ReadNonEmptyString("Enter Destination State: ");
                string priority = InputHelper.ReadNonEmptyString("Enter Priority Level (High/Urgent): ");
                int hours = InputHelper.ReadInt("Enter Expected Delivery Hours: ");
                insuranceCharge = InputHelper.ReadDecimal("Enter Optional Express Insurance Charge (Rs.): ");
                shipment = new ExpressShipment(shipmentId, sender, receiver, source, destination, weight, dimensions, distance, state, priority, hours);
            }
            else
            {
                string country = InputHelper.ReadNonEmptyString("Enter Destination Country: ");
                customsCharge = InputHelper.ReadDecimal("Enter Customs Charge (Rs.): ");
                var intlShipment = new InternationalShipment(shipmentId, sender, receiver, source, destination, weight, dimensions, country, customsCharge);
                insuranceCharge = intlShipment.CalculateInsurance();
                shipment = intlShipment;
            }

            _shipmentService.AddShipment(shipment);

            decimal totalDeliveryCharge = shipment.CalculateDeliveryCharge();

            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("          SHIPMENT BOOKING DETAILS");
            Console.WriteLine("========================================");
            Console.WriteLine();
            shipment.DisplayShipmentDetails();

            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("             SHIPMENT INVOICE");
            Console.WriteLine("========================================");
            Console.WriteLine();

            if (shipment is ExpressShipment)
            {
                decimal baseDomestic = (decimal)weight * 50m;
                decimal expressSurcharge = 200m;
                var bill = _shipmentService.CalculateShipmentBill(totalDeliveryCharge, insuranceCharge, 0m);

                Console.WriteLine($"Base Delivery Charge : Rs. {baseDomestic:F0}");
                Console.WriteLine($"Express Charge       : Rs. {expressSurcharge:F0}");
                Console.WriteLine($"Insurance Charge     : Rs. {insuranceCharge:F0}");
                Console.WriteLine($"Subtotal             : Rs. {bill.Subtotal:F0}");
                Console.WriteLine($"GST (18%)            : Rs. {bill.GstAmount:F0}");
                Console.WriteLine("----------------------------------------");
                Console.WriteLine($"Final Amount         : Rs. {bill.FinalAmount:F0}");
                Console.WriteLine("----------------------------------------");
            }
            else if (shipment is InternationalShipment intl)
            {
                decimal baseIntlCharge = intl.InternationalShippingCharge;
                var bill = _shipmentService.CalculateShipmentBill(baseIntlCharge, insuranceCharge, customsCharge);

                Console.WriteLine($"Intl Shipping Charge : Rs. {baseIntlCharge:F0}");
                Console.WriteLine($"Customs Charge       : Rs. {customsCharge:F0}");
                Console.WriteLine($"Insurance Charge     : Rs. {insuranceCharge:F0}");
                Console.WriteLine($"Subtotal             : Rs. {bill.Subtotal:F0}");
                Console.WriteLine($"GST (18%)            : Rs. {bill.GstAmount:F0}");
                Console.WriteLine("----------------------------------------");
                Console.WriteLine($"Final Amount         : Rs. {bill.FinalAmount:F0}");
                Console.WriteLine("----------------------------------------");
            }
            else
            {
                var bill = _shipmentService.CalculateShipmentBill(totalDeliveryCharge, insuranceCharge, 0m);

                Console.WriteLine($"Base Delivery Charge : Rs. {totalDeliveryCharge:F0}");
                Console.WriteLine($"Subtotal             : Rs. {bill.Subtotal:F0}");
                Console.WriteLine($"GST (18%)            : Rs. {bill.GstAmount:F0}");
                Console.WriteLine("----------------------------------------");
                Console.WriteLine($"Final Amount         : Rs. {bill.FinalAmount:F0}");
                Console.WriteLine("----------------------------------------");
            }

            Console.WriteLine();
            Console.WriteLine("Shipment Booked Successfully!");
        }

        private static void DisplayAllShipmentsFlow()
        {
            Shipment[] shipments = _shipmentService.GetAllShipments();
            if (shipments.Length == 0)
            {
                Console.WriteLine("No shipments booked yet.");
                return;
            }

            Console.WriteLine("========================================");
            Console.WriteLine("           ALL BOOKED SHIPMENTS");
            Console.WriteLine("========================================");
            foreach (Shipment s in shipments)
            {
                s.DisplayShipmentDetails();
                Console.WriteLine($"Total Delivery Charge: Rs. {s.CalculateDeliveryCharge():F2}");
                Console.WriteLine("----------------------------------------");
            }
        }

        private static void TrackShipmentFlow()
        {
            string id = InputHelper.ReadNonEmptyString("Enter Shipment ID to Track: ");
            Shipment shipment = _shipmentService.FindShipmentById(id);

            Console.WriteLine();
            Console.WriteLine("--- Tracking Information ---");
            if (shipment is ITrackable trackable)
            {
                _deliveryService.ProcessTracking(trackable);
            }
            else
            {
                TrackingDetails basicTracking = new TrackingDetails(
                    $"DOM-{shipment.ShipmentId}",
                    $"{shipment.Source} -> {shipment.Destination}",
                    shipment.DeliveryStatus,
                    DateTime.Now);
                _deliveryService.DisplayTrackingInformation(basicTracking);
            }
        }

        private static void CalculateDeliveryChargesDemo()
        {
            Console.WriteLine("--- Early Binding (Method Overloading) ---");
            double weight = InputHelper.ReadDouble("Enter Weight (kg): ");
            double distance = InputHelper.ReadDouble("Enter Distance (km): ");
            decimal insurance = InputHelper.ReadDecimal("Enter Insurance Charge (Rs.): ");

            Console.WriteLine($"1. CalculateCharge(weight)                      : Rs. {_shipmentService.CalculateCharge(weight):F2}");
            Console.WriteLine($"2. CalculateCharge(weight, distance)            : Rs. {_shipmentService.CalculateCharge(weight, distance):F2}");
            Console.WriteLine($"3. CalculateCharge(weight, distance, insurance) : Rs. {_shipmentService.CalculateCharge(weight, distance, insurance):F2}");

            Console.WriteLine();
            Console.WriteLine("--- Late Binding (Runtime Polymorphism via Base Class Reference) ---");
            PackageDimensions sampleDim = new PackageDimensions(30, 20, 15);
            Shipment domRef = new DomesticShipment("DEMO1", "Ravi", "Sai", "Vijayawada", "Guntur", weight, sampleDim, distance, "AP");
            Shipment intlRef = new InternationalShipment("DEMO2", "Ravi", "John", "Vijayawada", "New York", weight, sampleDim, "USA", 500m);
            Shipment expRef = new ExpressShipment("DEMO3", "Ravi", "Sai", "Vijayawada", "Hyderabad", weight, sampleDim, distance, "Telangana", "Urgent", 12);

            Console.WriteLine($"Domestic Reference Charge      : Rs. {domRef.CalculateDeliveryCharge():F2}");
            Console.WriteLine($"International Reference Charge : Rs. {intlRef.CalculateDeliveryCharge():F2}");
            Console.WriteLine($"Express Reference Charge       : Rs. {expRef.CalculateDeliveryCharge():F2}");
        }

        private static void CalculatePackageDimensionsDemo()
        {
            double l = InputHelper.ReadDouble("Enter Length (cm): ");
            double w = InputHelper.ReadDouble("Enter Width (cm): ");
            double h = InputHelper.ReadDouble("Enter Height (cm): ");

            PackageDimensions original = new PackageDimensions(l, w, h);
            Console.WriteLine();
            Console.WriteLine("--- Original Struct Values ---");
            original.DisplayDimensions();

            PackageDimensions copy = original;
            copy.Length += 10;
            Console.WriteLine();
            Console.WriteLine("--- Copied Struct Values (Length + 10 cm) ---");
            copy.DisplayDimensions();

            Console.WriteLine();
            Console.WriteLine("--- Verify Original Struct Remains Unchanged ---");
            original.DisplayDimensions();
        }

        private static void UpdateDeliveryStatusFlow()
        {
            string id = InputHelper.ReadNonEmptyString("Enter Shipment ID: ");
            Shipment shipment = _shipmentService.FindShipmentById(id);

            Console.WriteLine($"Current Status: {shipment.DeliveryStatus}");
            Console.WriteLine("Available Statuses: Booked, In Transit, Out for Delivery, Delivered, Cancelled");
            string newStatus = InputHelper.ReadNonEmptyString("Enter New Delivery Status: ");

            if (string.Equals(newStatus, "Delivered", StringComparison.OrdinalIgnoreCase) && shipment is IDeliverable deliverable)
            {
                _deliveryService.ExecuteDelivery(deliverable);
            }
            else
            {
                shipment.UpdateDeliveryStatus(newStatus);
                Console.WriteLine($"Status updated to '{shipment.DeliveryStatus}'.");
            }
        }

        private static void CancelShipmentFlow()
        {
            string id = InputHelper.ReadNonEmptyString("Enter Shipment ID to Cancel: ");
            Shipment shipment = _shipmentService.FindShipmentById(id);

            if (shipment.DeliveryStatus == "Delivered")
            {
                Console.WriteLine("Cannot cancel a shipment that has already been delivered.");
                return;
            }

            shipment.UpdateDeliveryStatus("Cancelled");
            Console.WriteLine($"Shipment {shipment.ShipmentId} has been cancelled.");
        }

        private static void DisplayStatisticsFlow()
        {
            var stats = _shipmentService.GetShipmentStatistics();

            Console.WriteLine("--- Shipment Statistics (Named Tuple Access) ---");
            Console.WriteLine($"Total Shipments     : {stats.TotalShipments}");
            Console.WriteLine($"Delivered Shipments : {stats.DeliveredShipments}");
            Console.WriteLine($"Pending Shipments   : {stats.PendingShipments}");
            Console.WriteLine($"Cancelled Shipments : {stats.CancelledShipments}");

            var (total, delivered, pending, cancelled) = stats;
            Console.WriteLine();
            Console.WriteLine($"[Deconstructed Summary] Total={total}, Delivered={delivered}, Pending={pending}, Cancelled={cancelled}");
        }

        private static void RunExceptionAndModernTypesShowcase()
        {
            Console.WriteLine("========================================");
            Console.WriteLine("   MODERN TYPES & EXCEPTIONS SHOWCASE");
            Console.WriteLine("========================================");
            Console.WriteLine();

            Console.WriteLine("--- 1. Records Demonstration ---");
            Customer c1 = new Customer("C101", "Ravi Kumar", "ravi@mail.com", "9999999999", "Vijayawada");
            Customer c2 = new Customer("C101", "Ravi Kumar", "ravi@mail.com", "9999999999", "Vijayawada");

            Console.WriteLine($"Customer 1: {c1.CustomerName}, {c1.Address}");
            Console.WriteLine($"Customer 2: {c2.CustomerName}, {c2.Address}");
            Console.WriteLine($"Record Equality: {c1 == c2}");

            Customer updatedCustomer = c1 with { Address = "Hyderabad" };
            Console.WriteLine($"Original Address: {c1.Address}");
            Console.WriteLine($"Updated Address: {updatedCustomer.Address}");
            Console.WriteLine();

            Console.WriteLine("--- 2. Dynamic Type Demonstration ---");
            dynamic dynamicTracker = 1001;
            _deliveryService.DisplayTrackingInformation(dynamicTracker);

            dynamicTracker = "SH1001";
            _deliveryService.DisplayTrackingInformation(dynamicTracker);

            dynamicTracker = new TrackingDetails("SH1001", "Guntur Hub", "In Transit", DateTime.Now);
            _deliveryService.DisplayTrackingInformation(dynamicTracker);

            dynamicTracker = true;
            _deliveryService.DisplayTrackingInformation(dynamicTracker);

            try
            {
                Console.WriteLine(dynamicTracker.NonExistentProperty);
            }
            catch (RuntimeBinderException ex)
            {
                Console.WriteLine($"Caught RuntimeBinderException: {ex.Message}");
                Console.WriteLine();
            }

            Console.WriteLine("--- 3. Controlled Exception Handling Test Cases ---");

            try
            {
                double invalidWeight = double.Parse("HeavyBox");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"[Handled FormatException] {ex.Message}");
            }

            try
            {
                checked
                {
                    int max = int.MaxValue;
                    int overflow = max + 1;
                }
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"[Handled OverflowException] {ex.Message}");
            }

            for (int divisor = 0; divisor <= 0; divisor++)
            {
                try
                {
                    int charge = 500;
                    int split = charge / divisor;
                }
                catch (DivideByZeroException ex) when (divisor == 0)
                {
                    Console.WriteLine($"[Handled DivideByZeroException via 'when' filter] Divisor was zero: {ex.Message}");
                }
            }

            try
            {
                Shipment? uninitializedShipment = null;
                Console.WriteLine(uninitializedShipment!.ShipmentId);
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine($"[Handled NullReferenceException] {ex.Message}");
            }

            try
            {
                var outOfBounds = _shipmentService.GetShipmentAtIndex(999);
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine($"[Handled IndexOutOfRangeException] {ex.Message}");
            }

            try
            {
                string report = File.ReadAllText("NonExistentShipmentReport.txt");
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"[Handled FileNotFoundException] {ex.Message}");
            }

            try
            {
                var invalidDim = new PackageDimensions(-5, 10, 10);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"[Handled ArgumentException] {ex.Message}");
            }
        }
    }
}