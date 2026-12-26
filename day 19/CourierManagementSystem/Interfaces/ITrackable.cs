using CourierManagement.Models;

namespace CourierManagement.Interfaces
{
    public interface ITrackable
    {
        TrackingDetails TrackShipment();
        string GetCurrentLocation();
    }
}
