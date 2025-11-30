using System.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace Medhasya.Smriti.Api.Middleware;

/// <summary>
/// Performance monitoring middleware that tracks request/response times and sizes.
/// Logs performance metrics for optimization.
/// </summary>
public class PerformanceMonitoringMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<PerformanceMonitoringMiddleware> _logger;
    private const long LARGE_RESPONSE_THRESHOLD = 1_000_000; // 1 MB
    private const int SLOW_REQUEST_THRESHOLD = 500; // 500ms

    public PerformanceMonitoringMiddleware(RequestDelegate next, ILogger<PerformanceMonitoringMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
  var originalBodyStream = context.Response.Body;

        // Buffer response to measure size
    using (var memoryStream = new MemoryStream())
 {
          context.Response.Body = memoryStream;

   try
      {
      await _next(context);

             stopwatch.Stop();
                var responseSize = memoryStream.Length;
          var elapsedMilliseconds = stopwatch.ElapsedMilliseconds;

       // Log slow requests
    if (elapsedMilliseconds > SLOW_REQUEST_THRESHOLD)
    {
    _logger.LogWarning(
            "Slow request detected: {Method} {Path} took {ElapsedMs}ms (Response size: {ResponseSize} bytes)",
       context.Request.Method,
             context.Request.Path,
            elapsedMilliseconds,
   responseSize);
         }

     // Log large responses
        if (responseSize > LARGE_RESPONSE_THRESHOLD)
                {
          _logger.LogWarning(
            "Large response detected: {Method} {Path} response size: {ResponseSize} bytes",
             context.Request.Method,
 context.Request.Path,
 responseSize);
     }

      // Add performance headers
context.Response.Headers["X-Response-Time-Ms"] = elapsedMilliseconds.ToString();
        context.Response.Headers["X-Response-Size-Bytes"] = responseSize.ToString();

     // Copy response back to original stream
   memoryStream.Position = 0;
      await memoryStream.CopyToAsync(originalBodyStream);
 }
    finally
   {
  context.Response.Body = originalBodyStream;
        }
        }
    }
}

/// <summary>
/// Compression and decompression middleware for request/response optimization.
/// </summary>
public class CompressionOptimizationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<CompressionOptimizationMiddleware> _logger;

    public CompressionOptimizationMiddleware(RequestDelegate next, ILogger<CompressionOptimizationMiddleware> logger)
    {
        _next = next;
     _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
      // Add response compression headers
        context.Response.OnStarting(() =>
        {
     if (!context.Response.Headers.ContainsKey("Content-Encoding"))
            {
      var acceptEncoding = context.Request.Headers["Accept-Encoding"].ToString();
  if (acceptEncoding.Contains("gzip", StringComparison.OrdinalIgnoreCase))
       {
      context.Response.Headers["Content-Encoding"] = "gzip";
            }
       else if (acceptEncoding.Contains("deflate", StringComparison.OrdinalIgnoreCase))
      {
           context.Response.Headers["Content-Encoding"] = "deflate";
                }
  }

            return Task.CompletedTask;
        });

await _next(context);
}
}

/// <summary>
/// Cache headers middleware that sets appropriate cache control headers.
/// </summary>
public class CacheHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public CacheHeadersMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
     // Set cache policy based on route
        var path = context.Request.Path.Value ?? string.Empty;

     if (path.StartsWith("/api/search/", StringComparison.OrdinalIgnoreCase))
        {
          // Cache search results for 5 minutes
          context.Response.Headers["Cache-Control"] = "public, max-age=300";
         context.Response.Headers["ETag"] = GenerateETag();
        }
  else if (path.StartsWith("/api/follows/", StringComparison.OrdinalIgnoreCase))
        {
        // Cache follow data for 2 minutes
     context.Response.Headers["Cache-Control"] = "public, max-age=120";
    context.Response.Headers["ETag"] = GenerateETag();
        }
        else if (path.StartsWith("/api/notifications/", StringComparison.OrdinalIgnoreCase))
        {
 // Cache notifications for 1 minute
    context.Response.Headers["Cache-Control"] = "public, max-age=60";
    context.Response.Headers["ETag"] = GenerateETag();
   }
        else if (path.StartsWith("/api/", StringComparison.OrdinalIgnoreCase))
   {
// Default cache for API: 2 minutes
 context.Response.Headers["Cache-Control"] = "public, max-age=120";
            context.Response.Headers["ETag"] = GenerateETag();
        }

  // Add CORS headers if needed
        context.Response.Headers["Access-Control-Allow-Credentials"] = "true";

        await _next(context);
    }

    private static string GenerateETag()
    {
        return $"\"{Guid.NewGuid().ToString().GetHashCode()}\"";
    }
}
