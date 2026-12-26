namespace HttpResponseHandler.Exceptions.ClientErrors
{
    public class ConflictException : ClientErrorException
    {
        public ConflictException(
            string requestUrl,
            string message = "A resource conflict occurred (e.g., duplicate record already exists).")
            : base(409, "Conflict", requestUrl, message)
        {
        }
    }
}
