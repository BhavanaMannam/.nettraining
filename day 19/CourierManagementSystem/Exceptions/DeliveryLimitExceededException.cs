using System;

namespace CourierManagement.Exceptions
{
    public class DeliveryLimitExceededException : Exception
    {
        public DeliveryLimitExceededException()
            : base("Daily shipment booking limit exceeded.") { }

        public DeliveryLimitExceededException(string message)
            : base(message) { }

        public DeliveryLimitExceededException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
