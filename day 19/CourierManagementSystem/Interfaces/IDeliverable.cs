namespace CourierManagement.Interfaces
{
    public interface IDeliverable
    {
        void DeliverShipment();
        void UpdateDeliveryStatus(string newStatus);
    }
}
