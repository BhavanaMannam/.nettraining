using System;

namespace HttpResponseHandler.Exceptions
{
    public class HttpResponseException : Exception
    {
        public int StatusCode { get; }
        public string StatusName { get; }
        public string RequestUrl { get; }
        public DateTime Timestamp { get; }

        public HttpResponseException(int statusCode, string statusName, string requestUrl, string message)
            : base(message)
        {
            StatusCode = statusCode;
            StatusName = statusName;
            RequestUrl = requestUrl;
            Timestamp = DateTime.Now;
        }
    }
}
