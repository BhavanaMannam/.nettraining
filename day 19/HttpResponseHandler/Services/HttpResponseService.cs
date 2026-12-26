using System;
using System.Collections.Generic;
using HttpResponseHandler.Models;
using HttpResponseHandler.Exceptions;
using HttpResponseHandler.Exceptions.Redirection;
using HttpResponseHandler.Exceptions.ClientErrors;
using HttpResponseHandler.Exceptions.ServerErrors;
using HttpNotImplementedException = HttpResponseHandler.Exceptions.ServerErrors.NotImplementedException;

namespace HttpResponseHandler.Services
{
    public class HttpResponseService
    {
        // Static counters as required
        public static int TotalRequests { get; private set; } = 0;
        public static int SuccessfulResponses { get; private set; } = 0;
        public static int RedirectionResponses { get; private set; } = 0;
        public static int ClientSideErrors { get; private set; } = 0;
        public static int ServerSideErrors { get; private set; } = 0;

        private static readonly List<RequestLog> _requestHistory = new List<RequestLog>();
        private static readonly ApiResponse _cachedProfileResponse = new ApiResponse(
            200,
            "OK",
            "Cached profile payload loaded from local cache.",
            new { UserId = 101, Name = "Ravi Kumar", City = "Vijayawada" },
            DateTime.Now.AddMinutes(-15)
        );

        public void ProcessRequest(int statusCode, string? customUrl = null, string httpMethod = "GET")
        {
            TotalRequests++;
            string requestUrl = string.IsNullOrWhiteSpace(customUrl)
                ? GetDefaultUrlForStatus(statusCode)
                : customUrl.Trim();

            try
            {
                ValidateRequest(requestUrl, httpMethod);
                HandleResponse(statusCode, requestUrl, httpMethod);
            }
            catch (HttpResponseException)
            {
                // Demonstrate exception rethrowing using `throw;` so Program.cs handles categorized catch blocks & filters
                throw;
            }
        }

        public void ValidateRequest(string requestUrl, string httpMethod)
        {
            if (string.IsNullOrWhiteSpace(requestUrl) || !requestUrl.StartsWith("/"))
            {
                ClientSideErrors++;
                RecordHistory(requestUrl, httpMethod, 400, "Bad Request", "Client Error");
                throw new BadRequestException(requestUrl, "Request URL must begin with '/'.");
            }
        }

        public void AuthenticateUser(bool hasValidToken, string requestUrl)
        {
            if (!hasValidToken)
            {
                throw new UnauthorizedException(requestUrl, "Login failed: missing or invalid authentication token.");
            }
        }

        public void AuthorizeUser(string role, string requestUrl)
        {
            if (!string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                throw new ForbiddenException(requestUrl, "You do not have permission to access this resource.");
            }
        }

        public object FindResource(int resourceId, string requestUrl)
        {
            if (resourceId <= 0 || resourceId > 100)
            {
                throw new NotFoundException(requestUrl, $"Resource with ID {resourceId} does not exist.");
            }
            return new { Id = resourceId, Status = "Active" };
        }

        public void RedirectRequest(int statusCode, string requestUrl, string redirectUrl, string httpMethod)
        {
            RedirectionResponses++;
            switch (statusCode)
            {
                case 301:
                    RecordHistory(requestUrl, httpMethod, 301, "Moved Permanently", "Redirection");
                    throw new MovedPermanentlyException(requestUrl, redirectUrl, "Resource has moved to a new location.");
                case 302:
                    RecordHistory(requestUrl, httpMethod, 302, "Found", "Redirection");
                    throw new FoundRedirectException(requestUrl, redirectUrl);
                case 303:
                    RecordHistory(requestUrl, httpMethod, 303, "See Other", "Redirection");
                    throw new SeeOtherException(requestUrl, redirectUrl);
                case 307:
                    RecordHistory(requestUrl, httpMethod, 307, "Temporary Redirect", "Redirection");
                    throw new TemporaryRedirectException(requestUrl, redirectUrl);
                case 308:
                    RecordHistory(requestUrl, httpMethod, 308, "Permanent Redirect", "Redirection");
                    throw new PermanentRedirectException(requestUrl, redirectUrl);
                default:
                    throw new ArgumentOutOfRangeException(nameof(statusCode), $"Unsupported redirection status code: {statusCode}");
            }
        }

        public ApiResponse HandleResponse(int statusCode, string requestUrl = "/api/resource", string httpMethod = "GET")
        {
            // Simulated state flags for realistic scenario handling
            bool isAuthenticated = false;
            string currentUserRole = "User";
            int requestedResourceId = 999;
            bool emailAlreadyExists = true;
            bool formValidationFailed = true;
            bool rateLimitExceeded = true;
            bool isDatabaseDown = true;
            bool isMaintenanceMode = true;
            bool isUpstreamTimedOut = true;

            switch (statusCode)
            {
                // --- 2xx Successful Responses ---
                case 200:
                    SuccessfulResponses++;
                    var okResponse = new ApiResponse(200, "OK", "Request processed successfully.", new { User = "Ravi Kumar", Role = "Developer" }, DateTime.Now);
                    RecordHistory(requestUrl, httpMethod, 200, "OK", "Success");
                    DisplayResponse(requestUrl, okResponse);
                    return okResponse;

                case 201:
                    SuccessfulResponses++;
                    var createdResponse = new ApiResponse(201, "Created", "New resource created successfully.", new { ResourceId = 102, CreatedAt = DateTime.Now }, DateTime.Now);
                    RecordHistory(requestUrl, httpMethod, 201, "Created", "Success");
                    DisplayResponse(requestUrl, createdResponse);
                    return createdResponse;

                case 202:
                    SuccessfulResponses++;
                    var acceptedResponse = new ApiResponse(202, "Accepted", "Request accepted for asynchronous background processing.", new { JobId = "JOB-7781" }, DateTime.Now);
                    RecordHistory(requestUrl, httpMethod, 202, "Accepted", "Success");
                    DisplayResponse(requestUrl, acceptedResponse);
                    return acceptedResponse;

                case 204:
                    SuccessfulResponses++;
                    var noContentResponse = new ApiResponse(204, "No Content", "Request processed successfully with no response body.", null, DateTime.Now);
                    RecordHistory(requestUrl, httpMethod, 204, "No Content", "Success");
                    DisplayResponse(requestUrl, noContentResponse);
                    return noContentResponse;

                // --- 3xx Redirection Responses ---
                case 301:
                    RedirectRequest(301, requestUrl, "/api/v2/profile", httpMethod);
                    break;

                case 302:
                    RedirectRequest(302, requestUrl, "/api/temp/offer-page", httpMethod);
                    break;

                case 303:
                    RedirectRequest(303, requestUrl, "/api/orders/receipt/501", httpMethod);
                    break;

                case 304:
                    // 304 Not Modified: Reuse cached response without throwing an exception
                    RedirectionResponses++;
                    var notModifiedResponse = new ApiResponse(
                        304,
                        "Not Modified",
                        "Resource has not changed since last request. Reusing cached response.",
                        _cachedProfileResponse.Data,
                        DateTime.Now);
                    RecordHistory(requestUrl, httpMethod, 304, "Not Modified", "Redirection (Cached)");
                    DisplayCachedResponse(requestUrl, notModifiedResponse);
                    return notModifiedResponse;

                case 307:
                    RedirectRequest(307, requestUrl, "/api/v2/payments/process", "POST");
                    break;

                case 308:
                    RedirectRequest(308, requestUrl, "/api/v2/users/register", "POST");
                    break;

                // --- 4xx Client-Side Errors ---
                case 400:
                    ClientSideErrors++;
                    RecordHistory(requestUrl, httpMethod, 400, "Bad Request", "Client Error");
                    throw new BadRequestException(requestUrl);

                case 401:
                    ClientSideErrors++;
                    RecordHistory(requestUrl, httpMethod, 401, "Unauthorized", "Client Error");
                    AuthenticateUser(isAuthenticated, requestUrl);
                    break;

                case 403:
                    ClientSideErrors++;
                    RecordHistory(requestUrl, httpMethod, 403, "Forbidden", "Client Error");
                    AuthorizeUser(currentUserRole, requestUrl);
                    break;

                case 404:
                    ClientSideErrors++;
                    RecordHistory(requestUrl, httpMethod, 404, "Not Found", "Client Error");
                    FindResource(requestedResourceId, requestUrl);
                    break;

                case 405:
                    ClientSideErrors++;
                    RecordHistory(requestUrl, "DELETE", 405, "Method Not Allowed", "Client Error");
                    throw new MethodNotAllowedException(requestUrl, "HTTP DELETE method is not supported on this endpoint.");

                case 408:
                    ClientSideErrors++;
                    RecordHistory(requestUrl, httpMethod, 408, "Request Timeout", "Client Error");
                    throw new RequestTimeoutException(requestUrl);

                case 409:
                    ClientSideErrors++;
                    RecordHistory(requestUrl, "POST", 409, "Conflict", "Client Error");
                    if (emailAlreadyExists)
                        throw new ConflictException(requestUrl, "Registration conflict: a user with this email already exists.");
                    break;

                case 422:
                    ClientSideErrors++;
                    RecordHistory(requestUrl, "POST", 422, "Unprocessable Content", "Client Error");
                    if (formValidationFailed)
                        throw new UnprocessableContentException(requestUrl, "Registration form contains invalid field values (e.g., invalid age or phone format).");
                    break;

                case 429:
                    ClientSideErrors++;
                    RecordHistory(requestUrl, httpMethod, 429, "Too Many Requests", "Client Error");
                    if (rateLimitExceeded)
                        throw new TooManyRequestsException(requestUrl, "Maximum API request limit (100 req/min) exceeded.");
                    break;

                // --- 5xx Server-Side Errors ---
                case 500:
                    ServerSideErrors++;
                    RecordHistory(requestUrl, httpMethod, 500, "Internal Server Error", "Server Error");
                    if (isDatabaseDown)
                        throw new InternalServerErrorException(requestUrl, "Unexpected database operation failure occurred.");
                    break;

                case 501:
                    ServerSideErrors++;
                    RecordHistory(requestUrl, "PATCH", 501, "Not Implemented", "Server Error");
                    throw new HttpNotImplementedException(requestUrl, "Requested server functionality is not yet implemented.");

                case 502:
                    ServerSideErrors++;
                    RecordHistory(requestUrl, httpMethod, 502, "Bad Gateway", "Server Error");
                    throw new BadGatewayException(requestUrl, "Upstream payment service returned an invalid response.");

                case 503:
                    ServerSideErrors++;
                    RecordHistory(requestUrl, httpMethod, 503, "Service Unavailable", "Server Error");
                    if (isMaintenanceMode)
                        throw new ServiceUnavailableException(requestUrl, "Server is temporarily unavailable.");
                    break;

                case 504:
                    ServerSideErrors++;
                    RecordHistory(requestUrl, httpMethod, 504, "Gateway Timeout", "Server Error");
                    if (isUpstreamTimedOut)
                        throw new GatewayTimeoutException(requestUrl, "Upstream analytics server failed to respond within the time limit.");
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(statusCode), $"HTTP status code {statusCode} is not supported by this simulator.");
            }

            return new ApiResponse(statusCode, "Processed", "Completed", null, DateTime.Now);
        }

        public void DisplayResponse(string requestUrl, ApiResponse response)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("            HTTP RESPONSE");
            Console.WriteLine("========================================");
            Console.WriteLine();
            Console.WriteLine($"Request URL : {requestUrl}");
            Console.WriteLine($"Status Code : {response.StatusCode}");
            Console.WriteLine($"Status Name : {response.StatusName}");
            Console.WriteLine($"Category    : Success");
            Console.WriteLine($"Message     : {response.Message}");
            Console.WriteLine($"Data        : {(response.Data ?? "null (No Content)")}");
            Console.WriteLine($"Record Info : {response}");
        }

        private void DisplayCachedResponse(string requestUrl, ApiResponse response)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("       CACHED RESPONSE (304)");
            Console.WriteLine("========================================");
            Console.WriteLine();
            Console.WriteLine($"Request URL : {requestUrl}");
            Console.WriteLine($"Status Code : {response.StatusCode}");
            Console.WriteLine($"Status Name : {response.StatusName}");
            Console.WriteLine($"Category    : Redirection (Cache Hit)");
            Console.WriteLine($"Message     : {response.Message}");
            Console.WriteLine($"Cached Data : {response.Data}");
            Console.WriteLine($"Cached At   : {_cachedProfileResponse.Timestamp:dd-MM-yyyy HH:mm:ss}");
        }

        public (int TotalRequests, int SuccessfulResponses, int RedirectionResponses, int ClientSideErrors, int ServerSideErrors) GetResponseStatistics()
        {
            return (
                TotalRequests: TotalRequests,
                SuccessfulResponses: SuccessfulResponses,
                RedirectionResponses: RedirectionResponses,
                ClientSideErrors: ClientSideErrors,
                ServerSideErrors: ServerSideErrors
            );
        }

        public IReadOnlyList<RequestLog> GetRequestHistory()
        {
            return _requestHistory.AsReadOnly();
        }

        private void RecordHistory(string url, string method, int statusCode, string statusName, string category)
        {
            _requestHistory.Add(new RequestLog(
                TotalRequests,
                url,
                method,
                statusCode,
                statusName,
                category,
                DateTime.Now
            ));
        }

        private static string GetDefaultUrlForStatus(int statusCode)
        {
            return statusCode switch
            {
                200 => "/api/profile",
                201 => "/api/users",
                202 => "/api/jobs/export",
                204 => "/api/notifications/clear",
                301 => "/api/v1/profile",
                302 => "/api/promo",
                303 => "/api/orders/checkout",
                304 => "/api/profile",
                307 => "/api/v1/payments/process",
                308 => "/api/v1/users/register",
                400 => "/api/orders",
                401 => "/api/auth/login",
                403 => "/api/admin/dashboard",
                404 => "/api/products/999",
                405 => "/api/status",
                408 => "/api/uploads/large-file",
                409 => "/api/auth/register",
                422 => "/api/auth/register",
                429 => "/api/search",
                500 => "/api/transactions",
                501 => "/api/v3/quantum-sync",
                502 => "/api/payments/gateway",
                503 => "/api/reports",
                504 => "/api/analytics/heavy-query",
                _ => "/api/unknown"
            };
        }
    }
}
