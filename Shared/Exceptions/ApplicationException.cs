namespace ExpoCbtApi.Shared.Exceptions;

public class AppException : Exception
{
    public int StatusCode { get; set; } = 400;
    public string? ErrorCode { get; set; }

    public AppException(string message, int statusCode = 400, string? errorCode = null)
        : base(message)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
    }
}

public class NotFoundException : AppException
{
    public NotFoundException(string message)
        : base(message, 404, "NOT_FOUND") { }
}

public class UnauthorizedException : AppException
{
    public UnauthorizedException(string message)
        : base(message, 401, "UNAUTHORIZED") { }
}

public class ForbiddenException : AppException
{
    public ForbiddenException(string message)
        : base(message, 403, "FORBIDDEN") { }
}

public class ConflictException : AppException
{
    public ConflictException(string message)
        : base(message, 409, "CONFLICT") { }
}

public class ValidationException : AppException
{
    public Dictionary<string, string[]> Errors { get; set; } = new();

    public ValidationException(string message, Dictionary<string, string[]>? errors = null)
        : base(message, 422, "VALIDATION_ERROR")
    {
        if (errors != null)
            Errors = errors;
    }
}
