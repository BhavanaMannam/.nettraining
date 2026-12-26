namespace HttpResponseHandler.Exceptions.ClientErrors
{
    public class MethodNotAllowedException : ClientErrorException
    {
        public MethodNotAllowedException(
            string requestUrl,
            string message = "The HTTP request method is not allowed for this endpoint.")
            : base(405, "Method Not Allowed", requestUrl, message)
        {
        }
    }
}
