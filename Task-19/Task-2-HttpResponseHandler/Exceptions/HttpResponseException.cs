
namespace Task2HttpResponseHandler.Exceptions;

public class HttpResponseException : Exception
{
    public int StatusCode { get; }

    public HttpResponseException(int statusCode, string message)
        : base(message)
    {
        StatusCode = statusCode;
    }
}

public class BadRequestException : HttpResponseException
{
    public BadRequestException(string message) : base(400, message) { }
}

public class UnauthorizedException : HttpResponseException
{
    public UnauthorizedException(string message) : base(401, message) { }
}

public class ForbiddenException : HttpResponseException
{
    public ForbiddenException(string message) : base(403, message) { }
}

public class NotFoundException : HttpResponseException
{
    public NotFoundException(string message) : base(404, message) { }
}

public class ConflictException : HttpResponseException
{
    public ConflictException(string message) : base(409, message) { }
}

public class InternalServerException : HttpResponseException
{
    public InternalServerException(string message) : base(500, message) { }
}

public class ServiceUnavailableException : HttpResponseException
{
    public ServiceUnavailableException(string message) : base(503, message) { }
}
