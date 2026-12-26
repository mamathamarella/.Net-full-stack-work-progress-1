
using Task2HttpResponseHandler.Models;
using Task2HttpResponseHandler.Exceptions;

namespace Task2HttpResponseHandler.Services;

public class HttpResponseService
{
    private readonly List<ApiResponse> history = new();

    public ApiResponse CreateResponse(int statusCode)
    {
        string message = statusCode switch
        {
            200 => "OK - Request completed successfully",
            201 => "Created - Resource created successfully",
            202 => "Accepted - Request accepted",
            204 => "No Content",
            301 => "Moved Permanently",
            302 => "Found - Temporary Redirect",
            304 => "Not Modified - Use Cached Response",
            400 => "Bad Request",
            401 => "Unauthorized",
            403 => "Forbidden",
            404 => "Not Found",
            405 => "Method Not Allowed",
            408 => "Request Timeout",
            409 => "Conflict",
            429 => "Too Many Requests",
            500 => "Internal Server Error",
            501 => "Not Implemented",
            502 => "Bad Gateway",
            503 => "Service Unavailable",
            504 => "Gateway Timeout",
            _ => "Unknown HTTP Status Code"
        };

        string data = statusCode switch
        {
            >= 200 and < 300 => "Success Response Data",
            >= 300 and < 400 => "Redirection Information",
            >= 400 and < 500 => "Client Error Details",
            >= 500 and < 600 => "Server Error Details",
            _ => "Unknown Response Data"
        };

        ApiResponse response = new(
            statusCode,
            message,
            data,
            DateTime.Now
        );

        history.Add(response);
        return response;
    }

    public void ProcessResponse(int statusCode)
    {
        try
        {
            switch (statusCode)
            {
                case 200:
                case 201:
                case 202:
                case 204:
                    Console.WriteLine("SUCCESS RESPONSE");
                    break;

                case 301:
                case 302:
                case 304:
                    Console.WriteLine("REDIRECTION RESPONSE");
                    break;

                case 400:
                    throw new BadRequestException("Invalid request parameters.");

                case 401:
                    throw new UnauthorizedException("Authentication required.");

                case 403:
                    throw new ForbiddenException("Access denied.");

                case 404:
                    throw new NotFoundException("Requested resource not found.");

                case 409:
                    throw new ConflictException("Resource conflict detected.");

                case 500:
                    throw new InternalServerException("Internal server failure.");

                case 503:
                    throw new ServiceUnavailableException("Service temporarily unavailable.");

                default:
                    if (statusCode >= 400 && statusCode < 500)
                        throw new BadRequestException("Client error occurred.");

                    if (statusCode >= 500 && statusCode < 600)
                        throw new InternalServerException("Server error occurred.");

                    Console.WriteLine("Unknown or unsupported HTTP status code.");
                    break;
            }

            ApiResponse response = CreateResponse(statusCode);
            DisplayResponse(response);
        }
        catch (HttpResponseException ex)
        {
            ApiResponse response = CreateResponse(ex.StatusCode);

            Console.WriteLine("\nCUSTOM EXCEPTION");
            Console.WriteLine($"Exception Type : {ex.GetType().Name}");
            Console.WriteLine($"Status Code    : {ex.StatusCode}");
            Console.WriteLine($"Error Message  : {ex.Message}");
            Console.WriteLine($"Response       : {response.Message}");
        }
        finally
        {
            Console.WriteLine("HTTP response processing completed.");
        }
    }

    public void DisplayResponse(ApiResponse response)
    {
        Console.WriteLine("\n----- HTTP RESPONSE -----");
        Console.WriteLine($"Status Code : {response.StatusCode}");
        Console.WriteLine($"Message     : {response.Message}");
        Console.WriteLine($"Data        : {response.Data}");
        Console.WriteLine($"Timestamp   : {response.Timestamp}");
    }

    public void DisplayHistory()
    {
        if (history.Count == 0)
        {
            Console.WriteLine("No response history available.");
            return;
        }

        Console.WriteLine("\n----- RESPONSE HISTORY -----");

        foreach (ApiResponse response in history)
        {
            Console.WriteLine(
                $"{response.StatusCode} | {response.Message} | {response.Timestamp}");
        }
    }

    public void DisplayStatistics()
    {
        int success = history.Count(r => r.StatusCode >= 200 && r.StatusCode < 300);
        int redirect = history.Count(r => r.StatusCode >= 300 && r.StatusCode < 400);
        int clientError = history.Count(r => r.StatusCode >= 400 && r.StatusCode < 500);
        int serverError = history.Count(r => r.StatusCode >= 500 && r.StatusCode < 600);

        Console.WriteLine("\n----- HTTP STATISTICS -----");
        Console.WriteLine($"Total Requests : {history.Count}");
        Console.WriteLine($"Success        : {success}");
        Console.WriteLine($"Redirect       : {redirect}");
        Console.WriteLine($"Client Errors  : {clientError}");
        Console.WriteLine($"Server Errors  : {serverError}");
    }

    public void DisplayStatusCodeExamples()
    {
        Console.WriteLine("\n----- 2xx SUCCESS -----");
        Console.WriteLine("200 OK");
        Console.WriteLine("201 Created");
        Console.WriteLine("202 Accepted");
        Console.WriteLine("204 No Content");

        Console.WriteLine("\n----- 3xx REDIRECTION -----");
        Console.WriteLine("301 Moved Permanently");
        Console.WriteLine("302 Found");
        Console.WriteLine("304 Not Modified");

        Console.WriteLine("\n----- 4xx CLIENT ERROR -----");
        Console.WriteLine("400 Bad Request");
        Console.WriteLine("401 Unauthorized");
        Console.WriteLine("403 Forbidden");
        Console.WriteLine("404 Not Found");
        Console.WriteLine("409 Conflict");
        Console.WriteLine("429 Too Many Requests");

        Console.WriteLine("\n----- 5xx SERVER ERROR -----");
        Console.WriteLine("500 Internal Server Error");
        Console.WriteLine("502 Bad Gateway");
        Console.WriteLine("503 Service Unavailable");
        Console.WriteLine("504 Gateway Timeout");
    }
}
