using System;
using CourierManagement.Interfaces;

namespace CourierManagement.Models
{
    public class ExpressShipment : DomesticShipment, ITrackable, IDeliverable
    {
        public string PriorityLevel { get; set; }
        public int ExpectedDeliveryHours { get; set; }
        private string _currentLocation;

        public ExpressShipment(
            string shipmentId,
            string senderName,
            string receiverName,
            string source,
            string destination,
            double weight,
            PackageDimensions dimensions,
            double distance,
            string state,
            string priorityLevel,
            int expectedDeliveryHours)
            : base(shipmentId, senderName, receiverName, source, destination, weight, dimensions, distance, state)
        {
            PriorityLevel = priorityLevel;
            ExpectedDeliveryHours = expectedDeliveryHours;
            _currentLocation = $"{source} Express Hub";
        }

        public override decimal CalculateDeliveryCharge()
        {
            return base.CalculateDeliveryCharge() + 200m;
        }

        public override void DisplayShipmentDetails()
        {
            Console.WriteLine($"Shipment ID       : {ShipmentId}");
            Console.WriteLine($"Sender Name       : {SenderName}");
            Console.WriteLine($"Receiver Name     : {ReceiverName}");
            Console.WriteLine($"Shipment Type     : Express");
            Console.WriteLine($"Source            : {Source}");
            Console.WriteLine($"Destination       : {Destination}");
            Console.WriteLine($"State             : {State}");
            Console.WriteLine($"Distance          : {Distance} km");
            Console.WriteLine($"Priority Level    : {PriorityLevel}");
            Console.WriteLine($"Expected Delivery : Within {ExpectedDeliveryHours} hours");
            Console.WriteLine($"Package Weight    : {Weight} kg");
            Console.WriteLine($"Delivery Status   : {DeliveryStatus}");
        }

        public TrackingDetails TrackShipment()
        {
            return new TrackingDetails($"TRK-{ShipmentId}", GetCurrentLocation(), DeliveryStatus, DateTime.Now);
        }

        public string GetCurrentLocation()
        {
            return DeliveryStatus == "Delivered" ? Destination : _currentLocation;
        }

        public void DeliverShipment()
        {
            UpdateDeliveryStatus("Delivered");
            _currentLocation = Destination;
            Console.WriteLine($"[Express Delivery] Shipment {ShipmentId} delivered to {ReceiverName} at {Destination}.");
        }

        public override void UpdateDeliveryStatus(string newStatus)
        {
            base.UpdateDeliveryStatus(newStatus);
            if (DeliveryStatus == "In Transit")
                _currentLocation = $"En route from {Source} to {Destination}";
            else if (DeliveryStatus == "Out for Delivery")
                _currentLocation = $"{Destination} Local Dispatch Center";
            else if (DeliveryStatus == "Delivered")
                _currentLocation = Destination;
        }
    }
}
