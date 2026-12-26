namespace HttpResponseHandler.Exceptions.ClientErrors
{
    public class ForbiddenException : ClientErrorException
    {
        public ForbiddenException(
            string requestUrl,
            string message = "You do not have permission to access this resource.")
            : base(403, "Forbidden", requestUrl, message)
        {
        }
    }
}
