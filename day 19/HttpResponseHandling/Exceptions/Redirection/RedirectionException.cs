namespace HttpResponseHandler.Exceptions.Redirection
{
    public class RedirectionException : HttpResponseException
    {
        public string RedirectUrl { get; }
        public bool PreservesHttpMethod { get; }

        public RedirectionException(
            int statusCode,
            string statusName,
            string requestUrl,
            string redirectUrl,
            string message,
            bool preservesHttpMethod = false)
            : base(statusCode, statusName, requestUrl, message)
        {
            RedirectUrl = redirectUrl;
            PreservesHttpMethod = preservesHttpMethod;
        }
    }
}
