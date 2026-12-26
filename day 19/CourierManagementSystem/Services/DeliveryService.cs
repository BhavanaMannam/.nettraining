using System;
using CourierManagement.Interfaces;
using CourierManagement.Models;

namespace CourierManagement.Services
{
    public class DeliveryService
    {
        public void ProcessTracking(ITrackable trackableShipment)
        {
            TrackingDetails details = trackableShipment.TrackShipment();
            Console.WriteLine($"Tracking ID      : {details.TrackingId}");
            Console.WriteLine($"Current Location : {details.CurrentLocation}");
            Console.WriteLine($"Delivery Status  : {details.DeliveryStatus}");
            Console.WriteLine($"Last Updated     : {details.UpdatedDate:dd-MM-yyyy HH:mm:ss}");
        }

        public void ExecuteDelivery(IDeliverable deliverableShipment)
        {
            deliverableShipment.DeliverShipment();
        }

        public void ProcessInsurance(IInsurable insurableShipment)
        {
            insurableShipment.DisplayInsuranceDetails();
        }

        public void DisplayTrackingInformation(dynamic trackingInfo)
        {
            Console.WriteLine($"Value        : {trackingInfo}");
            Console.WriteLine($"Runtime Type : {trackingInfo.GetType().FullName}");
        }
    }
}
