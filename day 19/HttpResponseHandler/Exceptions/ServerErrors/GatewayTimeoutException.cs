namespace HttpResponseHandler.Exceptions.ServerErrors
{
    public class GatewayTimeoutException : ServerErrorException
    {
        public GatewayTimeoutException(
            string requestUrl,
            string message = "The upstream server failed to respond within the allowed time limit.")
            : base(504, "Gateway Timeout", requestUrl, message)
        {
        }
    }
}
