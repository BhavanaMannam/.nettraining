using System;

namespace CourierManagement.Models
{
    public record TrackingDetails(
        string TrackingId,
        string CurrentLocation,
        string DeliveryStatus,
        DateTime UpdatedDate
    );
}
