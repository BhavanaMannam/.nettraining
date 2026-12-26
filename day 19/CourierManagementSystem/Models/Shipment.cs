using System;
using CourierManagement.Exceptions;

namespace CourierManagement.Models
{
    public class Shipment
    {
        public string ShipmentId { get; set; }
        public string SenderName { get; set; }
        public string ReceiverName { get; set; }
        public string Source { get; set; }
        public string Destination { get; set; }
        public double Weight { get; set; }
        public DateTime BookingDate { get; set; }
        public string DeliveryStatus { get; set; }
        public PackageDimensions Dimensions { get; set; }

        public Shipment(
            string shipmentId,
            string senderName,
            string receiverName,
            string source,
            string destination,
            double weight,
            PackageDimensions dimensions)
        {
            if (weight <= 0 || weight > 50)
                throw new InvalidWeightException();

            if (string.IsNullOrWhiteSpace(destination) ||
                string.Equals(source.Trim(), destination.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new InvalidDestinationException();

            ShipmentId = shipmentId;
            SenderName = senderName;
            ReceiverName = receiverName;
            Source = source;
            Destination = destination;
            Weight = weight;
            Dimensions = dimensions;
            BookingDate = DateTime.Now;
            DeliveryStatus = "Booked";
        }

        public virtual decimal CalculateDeliveryCharge()
        {
            return (decimal)Weight * 50m;
        }

        public virtual void UpdateDeliveryStatus(string newStatus)
        {
            string[] validStatuses = { "Booked", "In Transit", "Out for Delivery", "Delivered", "Cancelled" };
            bool isValid = false;
            foreach (var status in validStatuses)
            {
                if (string.Equals(status, newStatus, StringComparison.OrdinalIgnoreCase))
                {
                    DeliveryStatus = status;
                    isValid = true;
                    break;
                }
            }

            if (!isValid)
                throw new ArgumentException($"Invalid delivery status '{newStatus}'. Allowed: Booked, In Transit, Out for Delivery, Delivered, Cancelled.");
        }

        public virtual void DisplayShipmentDetails()
        {
            Console.WriteLine($"Shipment ID       : {ShipmentId}");
            Console.WriteLine($"Sender Name       : {SenderName}");
            Console.WriteLine($"Receiver Name     : {ReceiverName}");
            Console.WriteLine($"Source            : {Source}");
            Console.WriteLine($"Destination       : {Destination}");
            Console.WriteLine($"Package Weight    : {Weight} kg");
            Console.WriteLine($"Booking Date      : {BookingDate:dd-MM-yyyy HH:mm}");
            Console.WriteLine($"Delivery Status   : {DeliveryStatus}");
        }
    }
}
