namespace HttpResponseHandler.Exceptions.ServerErrors
{
    public class NotImplementedException : ServerErrorException
    {
        public NotImplementedException(
            string requestUrl,
            string message = "The requested server functionality is not implemented.")
            : base(501, "Not Implemented", requestUrl, message)
        {
        }
    }
}
