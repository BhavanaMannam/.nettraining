namespace HttpResponseHandler.Exceptions.ClientErrors
{
    public class NotFoundException : ClientErrorException
    {
        public NotFoundException(
            string requestUrl,
            string message = "The requested resource could not be found.")
            : base(404, "Not Found", requestUrl, message)
        {
        }
    }
}
