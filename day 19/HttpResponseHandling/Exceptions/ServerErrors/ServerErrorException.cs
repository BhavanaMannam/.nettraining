namespace HttpResponseHandler.Exceptions.ServerErrors
{
    public class ServerErrorException : HttpResponseException
    {
        public ServerErrorException(int statusCode, string statusName, string requestUrl, string message)
            : base(statusCode, statusName, requestUrl, message)
        {
        }
    }
}
