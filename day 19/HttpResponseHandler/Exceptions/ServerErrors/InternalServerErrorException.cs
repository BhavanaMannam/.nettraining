namespace HttpResponseHandler.Exceptions.ServerErrors
{
    public class InternalServerErrorException : ServerErrorException
    {
        public InternalServerErrorException(
            string requestUrl,
            string message = "An unexpected internal server error occurred while processing the request.")
            : base(500, "Internal Server Error", requestUrl, message)
        {
        }
    }
}
