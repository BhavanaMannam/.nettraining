namespace HttpResponseHandler.Exceptions.Redirection
{
    public class SeeOtherException : RedirectionException
    {
        public SeeOtherException(
            string requestUrl,
            string redirectUrl,
            string message = "Refer to the target URI using a GET request.")
            : base(303, "See Other", requestUrl, redirectUrl, message, false)
        {
        }
    }
}
