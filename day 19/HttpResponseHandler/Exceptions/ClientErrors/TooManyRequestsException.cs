namespace HttpResponseHandler.Exceptions.ClientErrors
{
    public class TooManyRequestsException : ClientErrorException
    {
        public TooManyRequestsException(
            string requestUrl,
            string message = "Rate limit exceeded. Too many requests sent in a given amount of time.")
            : base(429, "Too Many Requests", requestUrl, message)
        {
        }
    }
}
