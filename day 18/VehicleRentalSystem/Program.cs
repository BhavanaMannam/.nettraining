using System;
using System.Collections.Generic;

namespace VehicleRentalSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RentalService service = new RentalService();
            RentalConfiguration config = RentalConfiguration.GetConfiguration();

            Console.WriteLine($"Configuration Loaded via Private Constructor Factory: Currency={config.CurrencySymbol}, DefaultDays={config.DefaultRentalDays}");

            // Seed at least two objects for each vehicle type (Car, Bike, Truck)
            Car car1 = new Car(101, "Hyundai Creta", "AP39AB1234", 1500m, "White", 5, "Petrol", true);
            Car car2 = new Car(102, "Maruti Swift", "AP39CD5678", 1200m, "Red", 5, "Diesel", true);

            Bike bike1 = new Bike(201, "Royal Enfield Classic", "AP39EF1111", 500m, "Black", 350, true, 35.0);
            Bike bike2 = new Bike(202, "Yamaha R15", "AP39GH2222", 650m, "Blue", 155, true, 45.0);

            Truck truck1 = new Truck(301, "Tata Ace Gold", "AP39IJ3333", 3000m, "Yellow", 1.5, 4, 1500);
            Truck truck2 = new Truck(302, "Ashok Leyland Ecomet", "AP39KL4444", 5500m, "Silver", 7.5, 6, 7500);

            service.AddVehicle(car1);
            service.AddVehicle(car2);
            service.AddVehicle(bike1);
            service.AddVehicle(bike2);
            service.AddVehicle(truck1);
            service.AddVehicle(truck2);

            // Seed sample customers using Named Arguments in different orders
            Customer c1 = service.RegisterCustomer(
                customerName: "Ravi Kumar",
                email: "ravi.kumar@example.com",
                phoneNumber: "9876543210",
                age: 28,
                city: "Vijayawada");
            c1.CustomerPin = 4321;

            Customer c2 = service.RegisterCustomer(
                city: "Hyderabad",
                age: 32,
                phoneNumber: "9123456789",
                email: "ananya.s@example.com",
                customerName: "Ananya Sharma");
            c2.CustomerPin = 9876;

            int choice = 0;

            do
            {
                Console.WriteLine("
========================================");
                Console.WriteLine("       VEHICLE RENTAL MANAGEMENT");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Add Vehicle");
                Console.WriteLine("2. Display All Vehicles");
                Console.WriteLine("3. Display Available Vehicles");
                Console.WriteLine("4. Register Customer");
                Console.WriteLine("5. Search Vehicle");
                Console.WriteLine("6. Book Vehicle");
                Console.WriteLine("7. Return Vehicle");
                Console.WriteLine("8. Calculate Rental Bill");
                Console.WriteLine("9. Display Booking History");
                Console.WriteLine("10. Display Company Statistics");
                Console.WriteLine("11. Run OOP, Type Casting & Overloading Demos");
                Console.WriteLine("12. Exit");
                Console.Write("Enter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input. Enter a number between 1 and 12.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddVehicleMenu(service);
                        break;

                    case 2:
                        foreach (Vehicle v in service.Vehicles)
                        {
                            v.DisplayVehicleDetails();
                        }
                        break;

                    case 3:
                        bool anyAvail = false;
                        foreach (Vehicle v in service.Vehicles)
                        {
                            if (v.IsAvailable)
                            {
                                v.DisplayVehicleDetails();
                                anyAvail = true;
                            }
                        }
                        if (!anyAvail)
                            Console.WriteLine("No vehicles are currently available.");
                        break;

                    case 4:
                        Console.Write("Enter Customer Name: ");
                        string cname = Console.ReadLine() ?? "Guest";
                        Console.Write("Enter Email: ");
                        string cemail = Console.ReadLine() ?? "guest@example.com";
                        Console.Write("Enter Phone Number: ");
                        string cphone = Console.ReadLine() ?? "9000000000";
                        Console.Write("Enter Age: ");
                        int.TryParse(Console.ReadLine(), out int cage);
                        Console.Write("Enter City: ");
                        string ccity = Console.ReadLine() ?? "Gudlavalleru";
                        Console.Write("Set 4-digit Customer PIN: ");
                        int.TryParse(Console.ReadLine(), out int cpin);

                        Customer newCust = service.RegisterCustomer(
                            customerName: cname,
                            email: cemail,
                            phoneNumber: cphone,
                            age: cage > 0 ? cage : 25,
                            city: ccity);
                        newCust.CustomerPin = cpin;
                        break;

                    case 5:
                        SearchVehicleMenu(service);
                        break;

                    case 6:
                        BookVehicleMenu(service);
                        break;

                    case 7:
                        Console.Write("Enter Vehicle ID to return: ");
                        if (int.TryParse(Console.ReadLine(), out int retId))
                        {
                            Vehicle? retVeh = service.SearchVehicle(retId);
                            if (retVeh != null && !retVeh.IsAvailable)
                            {
                                retVeh.ReturnVehicle();
                                foreach (Rental r in service.Bookings)
                                {
                                    if (r.VehicleId == retId && !r.IsReturned)
                                    {
                                        r.IsReturned = true;
                                        break;
                                    }
                                }
                                Console.WriteLine($"{retVeh.VehicleName} (ID: {retId}) has been returned and is now available.");
                            }
                            else
                            {
                                Console.WriteLine("Vehicle not found or is already available.");
                            }
                        }
                        break;

                    case 8:
                        Console.Write("Enter Rental Price Per Day (Rs.): ");
                        decimal.TryParse(Console.ReadLine(), out decimal rate);
                        Console.Write("Enter Number of Rental Days: ");
                        int.TryParse(Console.ReadLine(), out int days);

                        if (rate > 0 && Vehicle.ValidateRentalDays(days))
                        {
                            service.DisplayRentalPrice(in rate);
                            service.CalculateRentalBill(
                                rate,
                                days,
                                out decimal baseBill,
                                out decimal gstBill,
                                out decimal finalBill);

                            Console.WriteLine($"Rental Price Per Day : Rs. {rate}");
                            Console.WriteLine($"Rental Days          : {days}");
                            Console.WriteLine($"Base Rental Amount   : Rs. {baseBill}");
                            Console.WriteLine($"GST Amount           : Rs. {gstBill}");
                            Console.WriteLine($"Final Rental Amount  : Rs. {finalBill}");
                        }
                        else
                        {
                            Console.WriteLine("Invalid price or rental days.");
                        }
                        break;

                    case 9:
                        if (service.Bookings.Count == 0)
                        {
                            Console.WriteLine("No bookings recorded yet.");
                        }
                        else
                        {
                            foreach (Rental b in service.Bookings)
                            {
                                service.DisplayBooking(b.BookingId, b.CustomerName);
                                Console.WriteLine(
                                    $"   Vehicle: {b.VehicleName} | Days: {b.RentalDays} | Computed Base: Rs. {b.TotalRentalAmount} | " +
                                    $"Computed GST: Rs. {b.GSTAmount} | Final: Rs. {b.FinalInvoiceAmount:F2} | Status: {(b.IsReturned ? "Returned" : "Active")}");
                            }
                        }
                        break;

                    case 10:
                        Vehicle.DisplayCompanyDetails();
                        Vehicle.DisplayStatistics();
                        break;

                    case 11:
                        RunConceptDemonstrations(service);
                        break;

                    case 12:
                        Console.WriteLine("Exiting Vehicle Rental Management System. Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please select 1 - 12.");
                        break;
                }
            } while (choice != 12);
        }

        private static void AddVehicleMenu(RentalService service)
        {
            Console.WriteLine("Select Vehicle Type: 1. Car  2. Bike  3. Truck");
            int.TryParse(Console.ReadLine(), out int vType);

            Console.Write("Enter Vehicle ID: ");
            int.TryParse(Console.ReadLine(), out int id);
            Console.Write("Enter Vehicle Name: ");
            string name = Console.ReadLine() ?? "New Vehicle";
            Console.Write("Enter Registration Number: ");
            string reg = Console.ReadLine() ?? "AP39ZZ0000";
            Console.Write("Enter Rental Price/Day: ");
            decimal.TryParse(Console.ReadLine(), out decimal price);
            Console.Write("Enter Vehicle Color: ");
            string color = Console.ReadLine() ?? "White";

            if (vType == 1)
            {
                Console.Write("Number of Seats: ");
                int.TryParse(Console.ReadLine(), out int seats);
                Console.Write("Fuel Type: ");
                string fuel = Console.ReadLine() ?? "Petrol";
                Console.Write("AC Available (true/false): ");
                bool.TryParse(Console.ReadLine(), out bool ac);
                service.AddVehicle(new Car(id, name, reg, price > 0 ? price : 1500m, color, seats > 0 ? seats : 5, fuel, ac));
            }
            else if (vType == 2)
            {
                Console.Write("Engine Capacity (cc): ");
                int.TryParse(Console.ReadLine(), out int cc);
                Console.Write("Helmet Available (true/false): ");
                bool.TryParse(Console.ReadLine(), out bool helmet);
                Console.Write("Mileage (km/l): ");
                double.TryParse(Console.ReadLine(), out double mileage);
                service.AddVehicle(new Bike(id, name, reg, price > 0 ? price : 500m, color, cc > 0 ? cc : 150, helmet, mileage > 0 ? mileage : 40.0));
            }
            else if (vType == 3)
            {
                Console.Write("Loading Capacity (Tons): ");
                double.TryParse(Console.ReadLine(), out double cap);
                Console.Write("Number of Wheels: ");
                int.TryParse(Console.ReadLine(), out int wheels);
                Console.Write("Maximum Load (kg): ");
                double.TryParse(Console.ReadLine(), out double maxLoad);
                service.AddVehicle(new Truck(id, name, reg, price > 0 ? price : 3000m, color, cap > 0 ? cap : 2.0, wheels > 0 ? wheels : 6, maxLoad > 0 ? maxLoad : 2000));
            }
            else
            {
                Console.WriteLine("Invalid vehicle type.");
                return;
            }
            Console.WriteLine("Vehicle added successfully!");
        }

        private static void SearchVehicleMenu(RentalService service)
        {
            Console.WriteLine("Search by: 1. Vehicle ID  2. Vehicle Name  3. Max Rental Price");
            int.TryParse(Console.ReadLine(), out int sChoice);

            if (sChoice == 1)
            {
                Console.Write("Enter Vehicle ID: ");
                int.TryParse(Console.ReadLine(), out int vid);
                Vehicle? v = service.SearchVehicle(vid);
                if (v != null) v.DisplayVehicleDetails();
                else Console.WriteLine("No vehicle found.");
            }
            else if (sChoice == 2)
            {
                Console.Write("Enter Vehicle Name: ");
                string vname = Console.ReadLine() ?? "";
                List<Vehicle> list = service.SearchVehicle(vname);
                if (list.Count == 0) Console.WriteLine("No matching vehicles.");
                foreach (Vehicle v in list) v.DisplayVehicleDetails();
            }
            else if (sChoice == 3)
            {
                Console.Write("Enter Maximum Rental Price/Day: ");
                decimal.TryParse(Console.ReadLine(), out decimal maxPrice);
                List<Vehicle> list = service.SearchVehicle(maxPrice);
                if (list.Count == 0) Console.WriteLine("No vehicles within that budget.");
                foreach (Vehicle v in list) v.DisplayVehicleDetails();
            }
        }

        private static void BookVehicleMenu(RentalService service)
        {
            Console.Write("Enter Vehicle ID to book: ");
            int.TryParse(Console.ReadLine(), out int vid);
            Console.Write("Enter Customer Name: ");
            string custName = Console.ReadLine() ?? "Ravi Kumar";
            Console.Write("Enter Rental Days (default 1): ");
            if (!int.TryParse(Console.ReadLine(), out int days) || days <= 0) days = 1;
            Console.Write("Extra Insurance Required? (y/n): ");
            bool ins = (Console.ReadLine() ?? "").Trim().Equals("y", StringComparison.OrdinalIgnoreCase);
            Console.Write("Enter Discount Percentage (e.g., 10): ");
            decimal.TryParse(Console.ReadLine(), out decimal disc);

            service.BookVehicle(
                vehicleId: vid,
                customerName: custName,
                rentalDays: days,
                insuranceRequired: ins,
                discountPercentage: disc);
        }

        private static void RunConceptDemonstrations(RentalService service)
        {
            Console.WriteLine("
================ 1. IMPLICIT TYPE CASTING ================");
            byte byteVal = 42;
            int intFromByte = byteVal;
            long longFromInt = intFromByte;
            double doubleFromInt = intFromByte;
            char charVal = 'A';
            int intFromChar = charVal;
            Console.WriteLine($"byte ({byteVal}) -> int ({intFromByte})");
            Console.WriteLine($"int ({intFromByte}) -> long ({longFromInt})");
            Console.WriteLine($"int ({intFromByte}) -> double ({doubleFromInt:F1})");
            Console.WriteLine($"char ('{charVal}') -> int ({intFromChar})");

            Console.WriteLine("
================ 2. EXPLICIT TYPE CASTING ================");
            double dVal = 1599.85;
            int intFromDouble = (int)dVal;
            decimal decVal = 2499.99m;
            int intFromDecimal = (int)decVal;
            long bigLong = 500000L;
            int intFromLong = (int)bigLong;
            int asciiCode = 66;
            char charFromInt = (char)asciiCode;
            Console.WriteLine($"double ({dVal}) -> int ({intFromDouble}) [fractional truncation]");
            Console.WriteLine($"decimal ({decVal}) -> int ({intFromDecimal})");
            Console.WriteLine($"long ({bigLong}) -> int ({intFromLong})");
            Console.WriteLine($"int ({asciiCode}) -> char ('{charFromInt}')");

            Console.WriteLine("
================ 3. UPCASTING & RUNTIME POLYMORPHISM ================");
            Vehicle upCar = new Car(401, "Honda City", "AP39MN1111", 1500m, "Grey", 5, "Petrol", true);
            Vehicle upBike = new Bike(402, "KTM Duke", "AP39OP2222", 500m, "Orange", 200, true, 32.0);
            Vehicle upTruck = new Truck(403, "Mahindra Blazo", "AP39QR3333", 3000m, "Red", 12.0, 10, 12000);

            Console.WriteLine($"Upcast Car (2 days): Rs. {upCar.CalculateRental(2)}");
            Console.WriteLine($"Upcast Bike (2 days): Rs. {upBike.CalculateRental(2)}");
            Console.WriteLine($"Upcast Truck (2 days): Rs. {upTruck.CalculateRental(2)}");

            Console.WriteLine("
================ 4. SAFE DOWNCASTING ('is' / Pattern Matching) ================");
            if (upCar is Car downcastCar)
            {
                Console.WriteLine($"Downcast Car Seats: {downcastCar.NumberOfSeats}, Fuel: {downcastCar.FuelType}");
                downcastCar.OpenSunroof();
            }
            if (upBike is Bike downcastBike)
            {
                Console.WriteLine($"Downcast Bike Engine: {downcastBike.EngineCapacity}cc, Mileage: {downcastBike.Mileage}");
                downcastBike.ToggleKickstand();
            }
            if (upTruck is Truck downcastTruck)
            {
                Console.WriteLine($"Downcast Truck Capacity: {downcastTruck.LoadingCapacity} Tons");
                downcastTruck.EngageHydraulicLift();
            }
            if (upCar is Truck)
            {
                Console.WriteLine("Will not execute.");
            }
            else
            {
                Console.WriteLine("Safe check prevented InvalidCastException when testing Car as Truck.");
            }

            Console.WriteLine("
================ 5. COPY CONSTRUCTOR & PARAMS & OVERLOADING ================");
            Vehicle copiedVehicle = new Vehicle(upCar);
            Console.WriteLine($"Copied Vehicle ID: {copiedVehicle.VehicleId}, Name: {copiedVehicle.VehicleName}");

            Console.WriteLine($"params (0 args): Rs. {service.CalculateTotalAdditionalCharges()}");
            Console.WriteLine($"params (2 args): Rs. {service.CalculateTotalAdditionalCharges(100m, 500m)}");
            Console.WriteLine($"params (3 args): Rs. {service.CalculateTotalAdditionalCharges(100m, 500m, 200m)}");
            Console.WriteLine($"params (5 args): Rs. {service.CalculateTotalAdditionalCharges(100m, 500m, 200m, 150m, 50m)}");

            Console.WriteLine($"Overload CalculateBill(1000): Rs. {service.CalculateBill(1000m)}");
            Console.WriteLine($"Overload CalculateBill(1000, 3): Rs. {service.CalculateBill(1000m, 3)}");
            Console.WriteLine($"Overload CalculateBill(1000, 3, 10): Rs. {service.CalculateBill(1000m, 3, 10m)}");
            service.DisplayBooking(1001, "Ravi Kumar");
            service.DisplayBooking("Ravi Kumar", 1001);
            RentalService.DisplayStaticBooking(1002, "Ananya Sharma");
            RentalService.DisplayStaticBooking("Ananya Sharma", 1002);

            Console.WriteLine("
================ 6. OPTIONAL PARAMETERS COMBINATIONS ================");
            service.BookVehicle(101, "Ravi Kumar"); // Required parameters only
            service.BookVehicle(102, "Ananya Sharma", rentalDays: 3, discountPercentage: 10m); // Named + optional
        }
    }
}
