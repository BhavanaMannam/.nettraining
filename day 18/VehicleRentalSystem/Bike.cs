using System;

namespace VehicleRentalSystem
{
    public class Bike : Vehicle
    {
        public int EngineCapacity { get; set; }
        public bool HelmetAvailable { get; set; }
        public double Mileage { get; set; }

        public const decimal HELMET_CHARGE = 100m;

        public Bike(
            int vehicleId,
            string vehicleName,
            string registrationNumber,
            decimal rentalPricePerDay,
            string color,
            int engineCapacity,
            bool helmetAvailable,
            double mileage)
            : base(vehicleId, vehicleName, rentalPricePerDay)
        {
            this.RegistrationNumber = registrationNumber;
            this.VehicleColor = color;
            this.EngineCapacity = engineCapacity;
            this.HelmetAvailable = helmetAvailable;
            this.Mileage = mileage;
        }

        public override decimal CalculateRental(int days)
        {
            decimal baseRent = base.CalculateRental(days);
            return baseRent + HELMET_CHARGE;
        }

        public override void DisplayVehicleDetails()
        {
            base.DisplayVehicleDetails();
            Console.WriteLine($"Engine Capacity     : {this.EngineCapacity} cc");
            Console.WriteLine($"Helmet Available    : {(this.HelmetAvailable ? "Yes" : "No")}");
            Console.WriteLine($"Mileage             : {this.Mileage} km/l");
            Console.WriteLine($"Availability        : {(this.IsAvailable ? "Available" : "Rented")}");
        }

        public void ToggleKickstand()
        {
            Console.WriteLine($"[Bike Action] {this.VehicleName}: Kickstand checked.");
        }
    }
}
