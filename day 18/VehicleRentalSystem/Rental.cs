using System;

namespace VehicleRentalSystem
{
    public class Rental
    {
        public int BookingId { get; set; }
        public string CustomerName { get; set; }
        public int VehicleId { get; set; }
        public string VehicleName { get; set; }
        public decimal RentalPricePerDay { get; set; }
        public int RentalDays { get; set; }
        public decimal ExtraFixedCharge { get; set; }
        public decimal AdditionalCharges { get; set; }
        public decimal DiscountPercentage { get; set; }
        public bool IsReturned { get; set; }

        // Expression-bodied Computed Property
        public decimal TotalRentalAmount => this.RentalPricePerDay * this.RentalDays;

        // Computed Property for GSTAmount
        public decimal GSTAmount => this.TotalRentalAmount * Vehicle.GST_RATE / 100m;

        public decimal FinalInvoiceAmount { get; set; }

        public Rental(
            int bookingId,
            string customerName,
            Vehicle vehicle,
            int rentalDays,
            decimal extraFixedCharge,
            decimal additionalCharges,
            decimal discountPercentage)
        {
            this.BookingId = bookingId;
            this.CustomerName = customerName;
            this.VehicleId = vehicle.VehicleId;
            this.VehicleName = vehicle.VehicleName;
            this.RentalPricePerDay = vehicle.RentalPricePerDay;
            this.RentalDays = rentalDays;
            this.ExtraFixedCharge = extraFixedCharge;
            this.AdditionalCharges = additionalCharges;
            this.DiscountPercentage = discountPercentage;
            this.IsReturned = false;
        }
    }
}
