namespace HttpResponseHandler.Exceptions.ServerErrors
{
    public class ServiceUnavailableException : ServerErrorException
    {
        public ServiceUnavailableException(
            string requestUrl,
            string message = "Server is temporarily unavailable.")
            : base(503, "Service Unavailable", requestUrl, message)
        {
        }
    }
}
