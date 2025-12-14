using Microsoft.AspNetCore.Http;
using System.IO.Compression;
using System.Threading.Tasks;

namespace Medhasya.Smriti.Web.Middleware
{
    /// <summary>
    /// Middleware for GZIP compression of responses
    /// </summary>
    public class CompressionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<CompressionMiddleware> _logger;

        public CompressionMiddleware(RequestDelegate next, ILogger<CompressionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Check if client accepts gzip compression
            var acceptEncoding = context.Request.Headers["Accept-Encoding"].ToString();
            
            if (acceptEncoding.Contains("gzip", System.StringComparison.OrdinalIgnoreCase))
            {
                // Store the original body stream
                var originalBodyStream = context.Response.Body;

                using (var compressedStream = new GZipStream(originalBodyStream, CompressionMode.Compress))
                {
                    context.Response.Body = compressedStream;
                    context.Response.Headers["Content-Encoding"] = "gzip";
                    context.Response.Headers["Vary"] = "Accept-Encoding";

                    await _next(context);

                    try
                    {
                        await compressedStream.FlushAsync();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error flushing gzip stream");
                    }
                }

                context.Response.Body = originalBodyStream;
            }
            else if (acceptEncoding.Contains("deflate", System.StringComparison.OrdinalIgnoreCase))
            {
                var originalBodyStream = context.Response.Body;

                using (var compressedStream = new DeflateStream(originalBodyStream, CompressionMode.Compress))
                {
                    context.Response.Body = compressedStream;
                    context.Response.Headers["Content-Encoding"] = "deflate";
                    context.Response.Headers["Vary"] = "Accept-Encoding";

                    await _next(context);

                    try
                    {
                        await compressedStream.FlushAsync();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error flushing deflate stream");
                    }
                }

                context.Response.Body = originalBodyStream;
            }
            else
            {
                await _next(context);
            }
        }
    }
}
