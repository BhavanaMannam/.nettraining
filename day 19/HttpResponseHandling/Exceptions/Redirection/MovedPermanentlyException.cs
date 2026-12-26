namespace HttpResponseHandler.Exceptions.Redirection
{
    public class MovedPermanentlyException : RedirectionException
    {
        public MovedPermanentlyException(
            string requestUrl,
            string redirectUrl,
            string message = "The requested resource has moved permanently.")
            : base(301, "Moved Permanently", requestUrl, redirectUrl, message, false)
        {
        }
    }
}
