using System;
using HttpResponseHandler.Services;
using HttpResponseHandler.Exceptions;
using HttpResponseHandler.Exceptions.Redirection;
using HttpResponseHandler.Exceptions.ClientErrors;
using HttpResponseHandler.Exceptions.ServerErrors;
using HttpNotImplementedException = HttpResponseHandler.Exceptions.ServerErrors.NotImplementedException;

namespace HttpResponseHandler
{
    internal class Program
    {
        private static readonly HttpResponseService _httpService = new HttpResponseService();

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                DisplayMainMenu();
                int choice = ReadInt("Enter your choice: ");
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        SimulateCategoryMenu("Successful Responses (2xx)", new[]
                        {
                            "200 - OK",
                            "201 - Created",
                            "202 - Accepted",
                            "204 - No Content"
                        });
                        break;

                    case 2:
                        SimulateCategoryMenu("Redirection Responses (3xx)", new[]
                        {
                            "301 - Moved Permanently",
                            "302 - Found",
                            "303 - See Other",
                            "304 - Not Modified (Cached)",
                            "307 - Temporary Redirect (Preserves Method)",
                            "308 - Permanent Redirect (Preserves Method)"
                        });
                        break;

                    case 3:
                        SimulateCategoryMenu("Client-Side Errors (4xx)", new[]
                        {
                            "400 - Bad Request",
                            "401 - Unauthorized",
                            "403 - Forbidden",
                            "404 - Not Found",
                            "405 - Method Not Allowed",
                            "408 - Request Timeout",
                            "409 - Conflict",
                            "422 - Unprocessable Content",
                            "429 - Too Many Requests"
                        });
                        break;

                    case 4:
                        SimulateCategoryMenu("Server-Side Errors (5xx)", new[]
                        {
                            "500 - Internal Server Error",
                            "501 - Not Implemented",
                            "502 - Bad Gateway",
                            "503 - Service Unavailable",
                            "504 - Gateway Timeout"
                        });
                        break;

                    case 5:
                        SimulateCustomStatusCode();
                        break;

                    case 6:
                        DisplayRequestHistory();
                        break;

                    case 7:
                        DisplayResponseStatistics();
                        break;

                    case 8:
                        running = false;
                        Console.WriteLine("Exiting HTTP Response Handling System. Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please enter a number between 1 and 8.");
                        Console.WriteLine();
                        break;
                }
            }
        }

        private static void DisplayMainMenu()
        {
            Console.WriteLine("========================================");
            Console.WriteLine("      HTTP RESPONSE HANDLING SYSTEM");
            Console.WriteLine("========================================");
            Console.WriteLine();
            Console.WriteLine("1. Simulate Successful Response");
            Console.WriteLine("2. Simulate Redirection Response");
            Console.WriteLine("3. Simulate Client-Side Error");
            Console.WriteLine("4. Simulate Server-Side Error");
            Console.WriteLine("5. Enter Custom HTTP Status Code");
            Console.WriteLine("6. Display Request History");
            Console.WriteLine("7. Display Response Statistics");
            Console.WriteLine("8. Exit");
            Console.WriteLine();
        }

        private static void SimulateCategoryMenu(string categoryTitle, string[] options)
        {
            Console.WriteLine($"--- {categoryTitle} ---");
            foreach (string opt in options)
            {
                Console.WriteLine($"  {opt}");
            }
            Console.WriteLine();

            int statusCode = ReadInt("Enter HTTP Status Code: ");
            Console.WriteLine();
            ExecuteHttpSimulation(statusCode);
        }

        private static void SimulateCustomStatusCode()
        {
            int statusCode = ReadInt("Enter any HTTP Status Code (e.g., 200, 301, 404, 503): ");
            Console.Write("Enter Request URL (or press Enter for default): ");
            string? customUrl = Console.ReadLine();
            Console.WriteLine();

            ExecuteHttpSimulation(statusCode, customUrl);
        }

        private static void ExecuteHttpSimulation(int statusCode, string? customUrl = null)
        {
            bool requestAttempted = false;

            try
            {
                requestAttempted = true;
                _httpService.ProcessRequest(statusCode, customUrl);
            }
            // 1. Specific Custom Exceptions & Exception Filters (`when`)
            catch (UnauthorizedException ex) when (ex.StatusCode == 401)
            {
                DisplayClientError(ex, "Authentication Filter Triggered (401)");
            }
            catch (TooManyRequestsException ex) when (ex.StatusCode == 429)
            {
                DisplayClientError(ex, "Rate Limit Filter Triggered (429)");
            }
            catch (BadRequestException ex)
            {
                DisplayClientError(ex);
            }
            catch (ForbiddenException ex)
            {
                DisplayClientError(ex);
            }
            catch (NotFoundException ex)
            {
                DisplayClientError(ex);
            }
            catch (MethodNotAllowedException ex)
            {
                DisplayClientError(ex);
            }
            catch (RequestTimeoutException ex)
            {
                DisplayClientError(ex);
            }
            catch (ConflictException ex)
            {
                DisplayClientError(ex);
            }
            catch (UnprocessableContentException ex)
            {
                DisplayClientError(ex);
            }
            catch (ServiceUnavailableException ex) when (ex.StatusCode == 503)
            {
                DisplayServerError(ex, "Temporary Server Failure Filter Triggered (503)");
            }
            catch (GatewayTimeoutException ex) when (ex.StatusCode == 504)
            {
                DisplayServerError(ex, "Gateway Timeout Filter Triggered (504)");
            }
            catch (InternalServerErrorException ex)
            {
                DisplayServerError(ex);
            }
            catch (HttpNotImplementedException ex)
            {
                DisplayServerError(ex);
            }
            catch (BadGatewayException ex)
            {
                DisplayServerError(ex);
            }
            catch (MovedPermanentlyException ex)
            {
                DisplayRedirection(ex);
            }
            catch (FoundRedirectException ex)
            {
                DisplayRedirection(ex);
            }
            catch (SeeOtherException ex)
            {
                DisplayRedirection(ex);
            }
            catch (TemporaryRedirectException ex)
            {
                DisplayRedirection(ex);
            }
            catch (PermanentRedirectException ex)
            {
                DisplayRedirection(ex);
            }
            // 2. RedirectionException base catch
            catch (RedirectionException ex)
            {
                DisplayRedirection(ex);
            }
            // 3. ClientErrorException base catch
            catch (ClientErrorException ex)
            {
                DisplayClientError(ex);
            }
            // 4. ServerErrorException base catch
            catch (ServerErrorException ex)
            {
                DisplayServerError(ex);
            }
            // 5. HttpResponseException base catch
            catch (HttpResponseException ex)
            {
                Console.WriteLine("========================================");
                Console.WriteLine("        HTTP RESPONSE EXCEPTION");
                Console.WriteLine("========================================");
                Console.WriteLine();
                Console.WriteLine($"Request URL : {ex.RequestUrl}");
                Console.WriteLine($"Status Code : {ex.StatusCode}");
                Console.WriteLine($"Status Name : {ex.StatusName}");
                Console.WriteLine($"Exception   : {ex.GetType().Name}");
                Console.WriteLine($"Message     : {ex.Message}");
            }
            // 6. General Exception catch
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine("========================================");
                Console.WriteLine("         UNSUPPORTED STATUS CODE");
                Console.WriteLine("========================================");
                Console.WriteLine();
                Console.WriteLine($"Error   : {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected System Error: {ex.Message}");
            }
            finally
            {
                if (requestAttempted)
                {
                    Console.WriteLine();
                    Console.WriteLine("Request execution completed.");
                    Console.WriteLine($"Timestamp                : {DateTime.Now:dd-MM-yyyy HH:mm:ss}");
                    Console.WriteLine($"Total Processed Requests : {HttpResponseService.TotalRequests}");
                    Console.WriteLine();
                }
            }
        }

        private static void DisplayRedirection(RedirectionException ex)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("          REDIRECTION RESPONSE");
            Console.WriteLine("========================================");
            Console.WriteLine();
            Console.WriteLine($"Request URL  : {ex.RequestUrl}");
            Console.WriteLine($"Status Code  : {ex.StatusCode}");
            Console.WriteLine($"Status Name  : {ex.StatusName}");
            Console.WriteLine($"Redirect URL : {ex.RedirectUrl}");
            Console.WriteLine($"Message      : {ex.Message}");
            if (ex.PreservesHttpMethod)
            {
                Console.WriteLine("Method Rule  : Preserves original HTTP method and request body.");
            }
        }

        private static void DisplayClientError(ClientErrorException ex, string? filterNote = null)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("          CLIENT-SIDE ERROR");
            Console.WriteLine("========================================");
            Console.WriteLine();
            Console.WriteLine($"Request URL : {ex.RequestUrl}");
            Console.WriteLine($"Status Code : {ex.StatusCode}");
            Console.WriteLine($"Status Name : {ex.StatusName}");
            Console.WriteLine($"Exception   : {ex.GetType().Name}");
            if (!string.IsNullOrEmpty(filterNote))
            {
                Console.WriteLine($"Filter Note : {filterNote}");
            }
            Console.WriteLine($"Message     : {ex.Message}");
        }

        private static void DisplayServerError(ServerErrorException ex, string? filterNote = null)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("          SERVER-SIDE ERROR");
            Console.WriteLine("========================================");
            Console.WriteLine();
            Console.WriteLine($"Request URL : {ex.RequestUrl}");
            Console.WriteLine($"Status Code : {ex.StatusCode}");
            Console.WriteLine($"Status Name : {ex.StatusName}");
            Console.WriteLine($"Exception   : {ex.GetType().Name}");
            if (!string.IsNullOrEmpty(filterNote))
            {
                Console.WriteLine($"Filter Note : {filterNote}");
            }
            Console.WriteLine($"Message     : {ex.Message}");
        }

        private static void DisplayRequestHistory()
        {
            var history = _httpService.GetRequestHistory();
            Console.WriteLine("========================================");
            Console.WriteLine("           REQUEST HISTORY");
            Console.WriteLine("========================================");
            Console.WriteLine();

            if (history.Count == 0)
            {
                Console.WriteLine("No HTTP requests have been processed yet.");
                Console.WriteLine();
                return;
            }

            foreach (var log in history)
            {
                Console.WriteLine($"#{log.RequestNumber} | [{log.Timestamp:HH:mm:ss}] {log.HttpMethod} {log.RequestUrl} -> {log.StatusCode} ({log.StatusName}) [{log.Category}]");
            }
            Console.WriteLine();
        }

        private static void DisplayResponseStatistics()
        {
            var stats = _httpService.GetResponseStatistics();

            Console.WriteLine("========================================");
            Console.WriteLine("          RESPONSE STATISTICS");
            Console.WriteLine("========================================");
            Console.WriteLine();
            Console.WriteLine($"Total Requests       : {stats.TotalRequests}");
            Console.WriteLine($"Successful Responses : {stats.SuccessfulResponses}");
            Console.WriteLine($"Redirection Responses: {stats.RedirectionResponses}");
            Console.WriteLine($"Client-Side Errors   : {stats.ClientSideErrors}");
            Console.WriteLine($"Server-Side Errors   : {stats.ServerSideErrors}");
            Console.WriteLine();
        }

        private static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (int.TryParse(input, out int value))
                {
                    return value;
                }
                Console.WriteLine("Invalid input. Please enter a numeric value.");
            }
        }
    }
}
