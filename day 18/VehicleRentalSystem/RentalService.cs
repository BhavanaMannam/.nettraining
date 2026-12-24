using System;
using System.Collections.Generic;

namespace VehicleRentalSystem
{
    public class RentalService
    {
        private List<Vehicle> vehicles = new List<Vehicle>();
        private List<Customer> customers = new List<Customer>();
        private List<Rental> bookings = new List<Rental>();
        private int nextBookingId = 1001;

        public List<Vehicle> Vehicles => vehicles;
        public List<Customer> Customers => customers;
        public List<Rental> Bookings => bookings;

        public void AddVehicle(Vehicle vehicle)
        {
            vehicles.Add(vehicle);
        }

        // ==================== METHOD PARAMETERS ====================

        // 1. out Parameter
        public void CalculateRentalBill(
            decimal rentalPricePerDay,
            int rentalDays,
            out decimal baseRentalAmount,
            out decimal gstAmount,
            out decimal finalRentalAmount)
        {
            baseRentalAmount = rentalPricePerDay * rentalDays;
            gstAmount = Vehicle.CalculateGST(baseRentalAmount);
            finalRentalAmount = baseRentalAmount + gstAmount;
        }

        // 2. in Parameter (read-only reference parameter)
        public void DisplayRentalPrice(in decimal rentalPrice)
        {
            // rentalPrice = 2000m; // Compile-time error CS8331: Cannot assign to variable 'in decimal' because it is a readonly variable
            Console.WriteLine($"[in Parameter] Read-only Rental Price/Day: Rs. {rentalPrice}");
        }

        // 3. Named Arguments Method
        public Customer RegisterCustomer(
            string customerName,
            string email,
            string phoneNumber,
            int age,
            string city)
        {
            Customer customer = new Customer(customerName, email, phoneNumber, age, city);
            customers.Add(customer);
            Console.WriteLine($"Customer Registered: {customerName} | {email} | {phoneNumber} | Age: {age} | City: {city}");
            return customer;
        }

        // 4. params Parameter
        public decimal CalculateTotalAdditionalCharges(params decimal[] charges)
        {
            decimal total = 0m;
            foreach (decimal charge in charges)
            {
                total += charge;
            }
            return total;
        }

        // 5. Optional Parameters
        public Rental? BookVehicle(
            int vehicleId,
            string customerName,
            int rentalDays = 1,
            bool insuranceRequired = false,
            decimal discountPercentage = 0m)
        {
            Vehicle? vehicle = SearchVehicle(vehicleId);
            if (vehicle == null)
            {
                Console.WriteLine($"Error: Vehicle with ID {vehicleId} not found.");
                return null;
            }

            if (!vehicle.IsAvailable)
            {
                Console.WriteLine($"Error: {vehicle.VehicleName} (ID: {vehicleId}) is currently rented.");
                return null;
            }

            if (!Vehicle.ValidateRentalDays(rentalDays))
            {
                Console.WriteLine($"Error: Rental days must be between 1 and {Vehicle.MAX_RENTAL_DAYS}.");
                return null;
            }

            // Runtime polymorphism via overridden CalculateRental(days)
            decimal polyRentalTotal = vehicle.CalculateRental(rentalDays);
            decimal baseRental = vehicle.RentalPricePerDay * rentalDays;
            decimal vehicleTypeExtra = polyRentalTotal - baseRental;

            decimal optionalInsurance = insuranceRequired ? 300m : 0m;
            decimal additionalCharges = CalculateTotalAdditionalCharges(optionalInsurance);

            decimal subtotal = baseRental + vehicleTypeExtra + additionalCharges;
            decimal discountAmount = subtotal * discountPercentage / 100m;
            decimal taxableAmount = subtotal - discountAmount;
            decimal gstAmount = Vehicle.CalculateGST(taxableAmount);
            decimal finalAmount = taxableAmount + gstAmount;

            Rental rental = new Rental(
                nextBookingId++,
                customerName,
                vehicle,
                rentalDays,
                vehicleTypeExtra,
                additionalCharges,
                discountPercentage);

            rental.FinalInvoiceAmount = finalAmount;
            bookings.Add(rental);

            vehicle.RentVehicle();
            Vehicle.totalBookings++;
            Vehicle.totalRevenue += finalAmount;

            Console.WriteLine("
========================================");
            Console.WriteLine("            RENTAL INVOICE");
            Console.WriteLine("========================================");
            Console.WriteLine($"Booking ID          : {rental.BookingId}");
            Console.WriteLine($"Customer Name       : {rental.CustomerName}");
            Console.WriteLine($"Vehicle Name        : {rental.VehicleName}");
            Console.WriteLine($"Rental Days         : {rental.RentalDays}");
            Console.WriteLine($"
Base Rental Amount  : Rs. {baseRental:F0}");
            if (vehicle is Car)
                Console.WriteLine($"Insurance Charge    : Rs. {vehicleTypeExtra:F0}");
            else if (vehicle is Bike)
                Console.WriteLine($"Helmet Charge       : Rs. {vehicleTypeExtra:F0}");
            else if (vehicle is Truck)
                Console.WriteLine($"Loading Charge      : Rs. {vehicleTypeExtra:F0}");
            if (optionalInsurance > 0)
                Console.WriteLine($"Extra Insurance     : Rs. {optionalInsurance:F0}");
            Console.WriteLine($"Subtotal            : Rs. {subtotal:F0}");
            Console.WriteLine($"Discount ({discountPercentage:F0}%)      : Rs. {discountAmount:F0}");
            Console.WriteLine($"Taxable Amount      : Rs. {taxableAmount:F0}");
            Console.WriteLine($"GST ({Vehicle.GST_RATE}%)           : Rs. {gstAmount:F0}");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"Final Rental Amount : Rs. {finalAmount:F0}");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Vehicle Booked Successfully!");

            return rental;
        }

        // ==================== METHOD OVERLOADING ====================

        // 1. Variation in Number of Parameters (Non-Static + Static)
        public decimal CalculateBill(decimal price)
        {
            return price + Vehicle.CalculateGST(price);
        }

        public decimal CalculateBill(decimal price, int days)
        {
            decimal baseAmt = price * days;
            return baseAmt + Vehicle.CalculateGST(baseAmt);
        }

        public decimal CalculateBill(decimal price, int days, decimal discount)
        {
            decimal baseAmt = price * days;
            decimal discounted = baseAmt - (baseAmt * discount / 100m);
            return discounted + Vehicle.CalculateGST(discounted);
        }

        public static decimal CalculateStaticBill(decimal price) => price;
        public static decimal CalculateStaticBill(decimal price, int days) => price * days;

        // 2. Variation in Data Types
        public Vehicle? SearchVehicle(int vehicleId)
        {
            foreach (Vehicle v in vehicles)
            {
                if (v.VehicleId == vehicleId)
                    return v;
            }
            return null;
        }

        public List<Vehicle> SearchVehicle(string vehicleName)
        {
            List<Vehicle> matches = new List<Vehicle>();
            foreach (Vehicle v in vehicles)
            {
                if (v.VehicleName.Contains(vehicleName, StringComparison.OrdinalIgnoreCase))
                    matches.Add(v);
            }
            return matches;
        }

        public List<Vehicle> SearchVehicle(decimal maximumRentalPrice)
        {
            List<Vehicle> matches = new List<Vehicle>();
            foreach (Vehicle v in vehicles)
            {
                if (v.RentalPricePerDay <= maximumRentalPrice)
                    matches.Add(v);
            }
            return matches;
        }

        // 3. Variation in Order of Parameters (Non-Static + Static)
        public void DisplayBooking(int bookingId, string customerName)
        {
            Console.WriteLine($"[Booking Lookup by ID First] Booking #{bookingId} -> Customer: {customerName}");
        }

        public void DisplayBooking(string customerName, int bookingId)
        {
            Console.WriteLine($"[Booking Lookup by Name First] Customer: {customerName} -> Booking #{bookingId}");
        }

        public static void DisplayStaticBooking(int bookingId, string customerName)
        {
            Console.WriteLine($"[Static Overload 1] ID: {bookingId}, Customer: {customerName}");
        }

        public static void DisplayStaticBooking(string customerName, int bookingId)
        {
            Console.WriteLine($"[Static Overload 2] Customer: {customerName}, ID: {bookingId}");
        }
    }
}
