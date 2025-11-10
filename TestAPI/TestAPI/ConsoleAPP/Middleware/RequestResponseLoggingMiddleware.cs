using Serilog;
using System.Text;

namespace ConsoleAPP.Middleware;

public class RequestResponseLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

    public RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip logging for Swagger endpoints
        if (context.Request.Path.StartsWithSegments("/swagger") ||
            context.Request.Path.StartsWithSegments("/_vs") ||
            context.Request.Path.StartsWithSegments("/_framework"))
        {
            await _next(context);
            return;
        }

        var start = DateTime.UtcNow;
        
        // Capture request
        var requestBody = await ReadRequestBody(context.Request);
        
        // Capture response
        var originalBodyStream = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        try
        {
            await _next(context);

            // Read response
            var responseBodyText = await ReadResponseBody(context.Response);
            
            // Log everything together
            var elapsed = (DateTime.UtcNow - start).TotalMilliseconds;

            var bodyForLog = string.IsNullOrEmpty(responseBodyText)
                ? string.Empty
                : TruncateIfNeeded(responseBodyText, 4096);

            _logger.LogInformation("{ResponseBody}", bodyForLog);

            // Copy response back
            await responseBody.CopyToAsync(originalBodyStream);
        }
        finally
        {
            context.Response.Body = originalBodyStream;
        }
    }

    private async Task<string> ReadRequestBody(HttpRequest request)
    {
        if (request.ContentLength == null || request.ContentLength == 0)
            return string.Empty;

        request.EnableBuffering();
        
        using var reader = new StreamReader(
            request.Body,
            encoding: Encoding.UTF8,
            detectEncodingFromByteOrderMarks: false,
            bufferSize: 1024,
            leaveOpen: true);
        
        var body = await reader.ReadToEndAsync();
        request.Body.Position = 0;
        
        return body;
    }

    private async Task<string> ReadResponseBody(HttpResponse response)
    {
        response.Body.Seek(0, SeekOrigin.Begin);
        var text = await new StreamReader(response.Body).ReadToEndAsync();
        response.Body.Seek(0, SeekOrigin.Begin);
        return text;
    }

    private static string TruncateIfNeeded(string? text, int max)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;
        return text!.Length <= max ? text : text.Substring(0, max) + "...";
    }
}
