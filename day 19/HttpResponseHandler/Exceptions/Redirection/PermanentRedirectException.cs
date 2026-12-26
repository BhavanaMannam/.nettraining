namespace HttpResponseHandler.Exceptions.Redirection
{
    public class PermanentRedirectException : RedirectionException
    {
        public PermanentRedirectException(
            string requestUrl,
            string redirectUrl,
            string message = "Permanent redirect; original HTTP method and body are preserved.")
            : base(308, "Permanent Redirect", requestUrl, redirectUrl, message, true)
        {
        }
    }
}
