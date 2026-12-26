namespace HttpResponseHandler.Exceptions.ClientErrors
{
    public class UnprocessableContentException : ClientErrorException
    {
        public UnprocessableContentException(
            string requestUrl,
            string message = "The request format is valid, but semantic validation failed on input fields.")
            : base(422, "Unprocessable Content", requestUrl, message)
        {
        }
    }
}
