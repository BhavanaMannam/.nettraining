namespace HttpResponseHandler.Exceptions.ClientErrors
{
    public class BadRequestException : ClientErrorException
    {
        public BadRequestException(
            string requestUrl,
            string message = "The server could not understand the request due to invalid syntax or malformed parameters.")
            : base(400, "Bad Request", requestUrl, message)
        {
        }
    }
}
