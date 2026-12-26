
namespace Task2HttpResponseHandler.Models;

public record ApiResponse(
    int StatusCode,
    string Message,
    string Data,
    DateTime Timestamp
);
