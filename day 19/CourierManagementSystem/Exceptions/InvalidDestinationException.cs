using System;

namespace CourierManagement.Exceptions
{
    public class InvalidDestinationException : Exception
    {
        public InvalidDestinationException()
            : base("Please provide a valid shipment destination.") { }

        public InvalidDestinationException(string message)
            : base(message) { }

        public InvalidDestinationException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
