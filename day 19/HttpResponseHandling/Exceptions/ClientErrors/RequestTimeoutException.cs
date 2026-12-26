namespace HttpResponseHandler.Exceptions.ClientErrors
{
    public class RequestTimeoutException : ClientErrorException
    {
        public RequestTimeoutException(
            string requestUrl,
            string message = "The server timed out waiting for the complete client request.")
            : base(408, "Request Timeout", requestUrl, message)
        {
        }
    }
}
