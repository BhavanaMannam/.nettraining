using System;

namespace HttpResponseHandler.Models
{
    public record RequestLog(
        int RequestNumber,
        string RequestUrl,
        string HttpMethod,
        int StatusCode,
        string StatusName,
        string Category,
        DateTime Timestamp
    );
}
