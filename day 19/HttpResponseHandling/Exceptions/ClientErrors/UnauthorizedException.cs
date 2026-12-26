namespace HttpResponseHandler.Exceptions.ClientErrors
{
    public class UnauthorizedException : ClientErrorException
    {
        public UnauthorizedException(
            string requestUrl,
            string message = "Authentication token is missing or invalid.")
            : base(401, "Unauthorized", requestUrl, message)
        {
        }
    }
}
