using System;

namespace VehicleRentalSystem
{
    public class Car : Vehicle
    {
        public int NumberOfSeats { get; set; }
        public string FuelType { get; set; }
        public bool IsACAvailable { get; set; }

        public const decimal INSURANCE_CHARGE = 500m;

        public Car(
            int vehicleId,
            string vehicleName,
            string registrationNumber,
            decimal rentalPricePerDay,
            string color,
            int numberOfSeats,
            string fuelType,
            bool isACAvailable)
            : base(vehicleId, vehicleName, rentalPricePerDay)
        {
            this.RegistrationNumber = registrationNumber;
            this.VehicleColor = color;
            this.NumberOfSeats = numberOfSeats;
            this.FuelType = fuelType;
            this.IsACAvailable = isACAvailable;
        }

        public override decimal CalculateRental(int days)
        {
            decimal baseRent = base.CalculateRental(days);
            return baseRent + INSURANCE_CHARGE;
        }

        public override void DisplayVehicleDetails()
        {
            base.DisplayVehicleDetails();
            Console.WriteLine($"Number of Seats     : {this.NumberOfSeats}");
            Console.WriteLine($"Fuel Type           : {this.FuelType}");
            Console.WriteLine($"AC Available        : {(this.IsACAvailable ? "Yes" : "No")}");
            Console.WriteLine($"Availability        : {(this.IsAvailable ? "Available" : "Rented")}");
        }

        public void OpenSunroof()
        {
            Console.WriteLine($"[Car Action] {this.VehicleName}: Sunroof opened.");
        }
    }
}
