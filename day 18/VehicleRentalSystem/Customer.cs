using System;

namespace VehicleRentalSystem
{
    public class Customer
    {
        private int customerPin;

        // Auto-Implemented Properties
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string PhoneNumber { get; set; }
        public int Age { get; set; }
        public string City { get; set; }

        // Write-Only Property (no get accessor, validates 4 digits, never prints PIN)
        public int CustomerPin
        {
            set
            {
                if (value >= 1000 && value <= 9999)
                {
                    this.customerPin = value;
                }
                else
                {
                    Console.WriteLine("Validation Error: Customer PIN must be exactly 4 digits (1000 - 9999).");
                }
            }
        }

        public Customer(string customerName, string customerEmail, string phoneNumber, int age, string city)
        {
            this.CustomerName = customerName;
            this.CustomerEmail = customerEmail;
            this.PhoneNumber = phoneNumber;
            this.Age = age;
            this.City = city;
        }

        public bool VerifyPin(int inputPin)
        {
            return this.customerPin == inputPin;
        }
    }
}
