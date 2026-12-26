namespace HttpResponseHandler.Exceptions.Redirection
{
    public class FoundRedirectException : RedirectionException
    {
        public FoundRedirectException(
            string requestUrl,
            string redirectUrl,
            string message = "The requested resource was found temporarily at a different URI.")
            : base(302, "Found", requestUrl, redirectUrl, message, false)
        {
        }
    }
}
