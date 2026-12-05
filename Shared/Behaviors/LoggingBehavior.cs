namespace ExpoCbtApi.Shared.Behaviors;

/// <summary>
/// Logging behavior for cross-cutting concerns
/// Can be used to log all HTTP requests/responses
/// </summary>
public class LoggingBehavior
{
    private readonly ILogger<LoggingBehavior> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior> logger)
    {
        _logger = logger;
    }

    public void LogRequest(string endpoint, string method, object? data = null)
    {
        _logger.LogInformation(
            "Request: {Method} {Endpoint} at {Timestamp}",
            method,
            endpoint,
            DateTime.UtcNow
        );

        if (data != null)
        {
            _logger.LogDebug("Request Data: {@Data}", data);
        }
    }

    public void LogResponse(string endpoint, int statusCode, long durationMs)
    {
        _logger.LogInformation(
            "Response: {Endpoint} - Status {StatusCode} - Duration {Duration}ms",
            endpoint,
            statusCode,
            durationMs
        );
    }

    public void LogError(string endpoint, Exception exception)
    {
        _logger.LogError(
            exception,
            "Error on {Endpoint} at {Timestamp}",
            endpoint,
            DateTime.UtcNow
        );
    }
}
