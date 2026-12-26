namespace HttpResponseHandler.Exceptions.Redirection
{
    public class TemporaryRedirectException : RedirectionException
    {
        public TemporaryRedirectException(
            string requestUrl,
            string redirectUrl,
            string message = "Temporary redirect; original HTTP method and body are preserved.")
            : base(307, "Temporary Redirect", requestUrl, redirectUrl, message, true)
        {
        }
    }
}
