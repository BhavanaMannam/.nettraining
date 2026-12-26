namespace HttpResponseHandler.Exceptions.ServerErrors
{
    public class BadGatewayException : ServerErrorException
    {
        public BadGatewayException(
            string requestUrl,
            string message = "The server received an invalid response from an upstream service.")
            : base(502, "Bad Gateway", requestUrl, message)
        {
        }
    }
}
