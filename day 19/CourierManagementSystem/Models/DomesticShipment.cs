using System;

namespace CourierManagement.Models
{
    public class DomesticShipment : Shipment
    {
        public double Distance { get; set; }
        public string State { get; set; }

        public DomesticShipment(
            string shipmentId,
            string senderName,
            string receiverName,
            string source,
            string destination,
            double weight,
            PackageDimensions dimensions,
            double distance,
            string state)
            : base(shipmentId, senderName, receiverName, source, destination, weight, dimensions)
        {
            if (distance <= 0)
                throw new ArgumentException("Distance must be greater than zero.");

            Distance = distance;
            State = state;
        }

        public override decimal CalculateDeliveryCharge()
        {
            return (decimal)Weight * 50m;
        }

        public override void DisplayShipmentDetails()
        {
            base.DisplayShipmentDetails();
            Console.WriteLine($"Shipment Type     : Domestic");
            Console.WriteLine($"State             : {State}");
            Console.WriteLine($"Distance          : {Distance} km");
        }
    }
}
