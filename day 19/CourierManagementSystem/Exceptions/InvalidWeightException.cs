using System;

namespace CourierManagement.Exceptions
{
    public class InvalidWeightException : Exception
    {
        public InvalidWeightException()
            : base("Package weight must be greater than 0 and not exceed 50 kg.") { }

        public InvalidWeightException(string message)
            : base(message) { }

        public InvalidWeightException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
