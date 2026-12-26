using System;
using CourierManagement.Interfaces;

namespace CourierManagement.Models
{
    public class InternationalShipment : Shipment, ITrackable, IInsurable, IDeliverable
    {
        public string DestinationCountry { get; set; }
        public decimal CustomsCharge { get; set; }
        public decimal InternationalShippingCharge { get; set; }
        private string _currentLocation;

        public InternationalShipment(
            string shipmentId,
            string senderName,
            string receiverName,
            string source,
            string destination,
            double weight,
            PackageDimensions dimensions,
            string destinationCountry,
            decimal customsCharge)
            : base(shipmentId, senderName, receiverName, source, destination, weight, dimensions)
        {
            if (customsCharge < 0)
                throw new ArgumentException("Customs charge cannot be negative.");

            DestinationCountry = destinationCountry;
            CustomsCharge = customsCharge;
            InternationalShippingCharge = (decimal)weight * 500m;
            _currentLocation = $"{source} International Gateway";
        }

        public override decimal CalculateDeliveryCharge()
        {
            InternationalShippingCharge = (decimal)Weight * 500m;
            return InternationalShippingCharge + CustomsCharge;
        }

        public override void DisplayShipmentDetails()
        {
            base.DisplayShipmentDetails();
            Console.WriteLine($"Shipment Type     : International");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Charge    : Rs. {CustomsCharge:F2}");
        }

        public TrackingDetails TrackShipment()
        {
            return new TrackingDetails($"INT-{ShipmentId}", GetCurrentLocation(), DeliveryStatus, DateTime.Now);
        }

        public string GetCurrentLocation()
        {
            return DeliveryStatus == "Delivered" ? $"{Destination}, {DestinationCountry}" : _currentLocation;
        }

        public decimal CalculateInsurance()
        {
            decimal calculated = (decimal)Weight * 50m;
            return calculated < 200m ? 200m : calculated;
        }

        public void DisplayInsuranceDetails()
        {
            Console.WriteLine($"[Insurance] Shipment {ShipmentId} insured for international transit. Premium: Rs. {CalculateInsurance():F2}");
        }

        public void DeliverShipment()
        {
            UpdateDeliveryStatus("Delivered");
            _currentLocation = $"{Destination}, {DestinationCountry}";
            Console.WriteLine($"[International Delivery] Shipment {ShipmentId} cleared customs and delivered in {DestinationCountry}.");
        }

        public override void UpdateDeliveryStatus(string newStatus)
        {
            base.UpdateDeliveryStatus(newStatus);
            if (DeliveryStatus == "In Transit")
                _currentLocation = $"International Air Transit -> {DestinationCountry}";
            else if (DeliveryStatus == "Out for Delivery")
                _currentLocation = $"{Destination}, {DestinationCountry} Customs Cleared - Out for Delivery";
            else if (DeliveryStatus == "Delivered")
                _currentLocation = $"{Destination}, {DestinationCountry}";
        }
    }
}
