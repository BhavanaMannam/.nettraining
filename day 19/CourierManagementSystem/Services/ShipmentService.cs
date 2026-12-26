using System;
using CourierManagement.Models;
using CourierManagement.Exceptions;

namespace CourierManagement.Services
{
    public class ShipmentService
    {
        private const int MaxDailyShipments = 20;
        private readonly Customer[] _customers = new Customer[50];
        private int _customerCount = 0;

        private readonly Shipment[] _shipments = new Shipment[MaxDailyShipments];
        private int _shipmentCount = 0;
        private int _nextIdNumber = 1001;

        public ShipmentService()
        {
            RegisterCustomer(new Customer("CUST01", "Ravi Kumar", "ravi.kumar@example.com", "9876543210", "Vijayawada"));
            RegisterCustomer(new Customer("CUST02", "Sai Kumar", "sai.kumar@example.com", "9123456780", "Hyderabad"));
        }

        public string GenerateShipmentId() => $"SH{_nextIdNumber++}";

        public void RegisterCustomer(Customer customer)
        {
            if (_customerCount >= _customers.Length)
                throw new InvalidOperationException("Customer directory capacity reached.");

            _customers[_customerCount++] = customer;
        }

        public Customer[] GetAllCustomers()
        {
            Customer[] result = new Customer[_customerCount];
            Array.Copy(_customers, result, _customerCount);
            return result;
        }

        public void AddShipment(Shipment shipment)
        {
            if (_shipmentCount >= MaxDailyShipments)
                throw new DeliveryLimitExceededException();

            _shipments[_shipmentCount++] = shipment;
        }

        public Shipment FindShipmentById(string shipmentId)
        {
            for (int i = 0; i < _shipmentCount; i++)
            {
                if (string.Equals(_shipments[i].ShipmentId, shipmentId, StringComparison.OrdinalIgnoreCase))
                    return _shipments[i];
            }
            throw new ShipmentNotFoundException();
        }

        public Shipment[] GetAllShipments()
        {
            Shipment[] result = new Shipment[_shipmentCount];
            Array.Copy(_shipments, result, _shipmentCount);
            return result;
        }

        public Shipment GetShipmentAtIndex(int index)
        {
            return _shipments[index];
        }

        public decimal CalculateCharge(double weight)
        {
            return (decimal)weight * 50m;
        }

        public decimal CalculateCharge(double weight, double distance)
        {
            return ((decimal)weight * 50m) + ((decimal)distance * 2m);
        }

        public decimal CalculateCharge(double weight, double distance, decimal insuranceCharge)
        {
            return ((decimal)weight * 50m) + ((decimal)distance * 2m) + insuranceCharge;
        }

        public (decimal Subtotal, decimal GstAmount, decimal FinalAmount) CalculateShipmentBill(
            decimal deliveryCharge,
            decimal insuranceCharge,
            decimal customsCharge)
        {
            decimal subtotal = deliveryCharge + insuranceCharge + customsCharge;
            decimal gstAmount = Math.Round(subtotal * 0.18m, 2);
            decimal finalAmount = subtotal + gstAmount;

            return (Subtotal: subtotal, GstAmount: gstAmount, FinalAmount: finalAmount);
        }

        public (int TotalShipments, int DeliveredShipments, int PendingShipments, int CancelledShipments) GetShipmentStatistics()
        {
            int delivered = 0;
            int pending = 0;
            int cancelled = 0;

            for (int i = 0; i < _shipmentCount; i++)
            {
                string status = _shipments[i].DeliveryStatus;
                if (status == "Delivered")
                    delivered++;
                else if (status == "Cancelled")
                    cancelled++;
                else
                    pending++;
            }

            return (
                TotalShipments: _shipmentCount,
                DeliveredShipments: delivered,
                PendingShipments: pending,
                CancelledShipments: cancelled
            );
        }
    }
}
