using System;

namespace VehicleRentalSystem
{
    public class Truck : Vehicle
    {
        public double LoadingCapacity { get; set; }
        public int NumberOfWheels { get; set; }
        public double MaximumLoad { get; set; }

        public const decimal LOADING_CHARGE = 1000m;

        public Truck(
            int vehicleId,
            string vehicleName,
            string registrationNumber,
            decimal rentalPricePerDay,
            string color,
            double loadingCapacity,
            int numberOfWheels,
            double maximumLoad)
            : base(vehicleId, vehicleName, rentalPricePerDay)
        {
            this.RegistrationNumber = registrationNumber;
            this.VehicleColor = color;
            this.LoadingCapacity = loadingCapacity;
            this.NumberOfWheels = numberOfWheels;
            this.MaximumLoad = maximumLoad;
        }

        public override decimal CalculateRental(int days)
        {
            decimal baseRent = base.CalculateRental(days);
            return baseRent + LOADING_CHARGE;
        }

        public override void DisplayVehicleDetails()
        {
            base.DisplayVehicleDetails();
            Console.WriteLine($"Loading Capacity    : {this.LoadingCapacity} Tons");
            Console.WriteLine($"Number of Wheels    : {this.NumberOfWheels}");
            Console.WriteLine($"Maximum Load        : {this.MaximumLoad} kg");
            Console.WriteLine($"Availability        : {(this.IsAvailable ? "Available" : "Rented")}");
        }

        public void EngageHydraulicLift()
        {
            Console.WriteLine($"[Truck Action] {this.VehicleName}: Hydraulic lift engaged.");
        }
    }
}
