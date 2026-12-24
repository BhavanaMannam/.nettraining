using System;

namespace VehicleRentalSystem
{
    // Demonstrates Private Constructor + Static Factory Method
    public class RentalConfiguration
    {
        public string CurrencySymbol { get; }
        public int DefaultRentalDays { get; }
        public decimal StandardDiscountRate { get; }

        // Private constructor prevents direct instantiation via 'new RentalConfiguration()'
        private RentalConfiguration()
        {
            CurrencySymbol = "Rs.";
            DefaultRentalDays = 1;
            StandardDiscountRate = 10.0m;
        }

        // Static method to create and return an instance
        public static RentalConfiguration GetConfiguration()
        {
            return new RentalConfiguration();
        }
    }
}
