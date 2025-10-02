using System.Diagnostics;

namespace ChildCreches.Middleware
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LoggingMiddleware> _logger;

        public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();
            var requestId = Guid.NewGuid().ToString();

            // Skip logging for static files and common requests to reduce noise
            var skipLogging = ShouldSkipLogging(context.Request.Path);

            // Log request (only if not skipped)
            if (!skipLogging)
            {
                _logger.LogInformation("Request {RequestId}: {Method} {Path} from {RemoteIpAddress}",
                    requestId,
                    context.Request.Method,
                    context.Request.Path,
                    context.Connection.RemoteIpAddress);
            }

            // Add request ID to response headers for tracking
            context.Response.Headers.Append("X-Request-ID", requestId);

            try
            {
                await _next(context);
            }
            finally
            {
                stopwatch.Stop();

                // Log response (only if not skipped or if there's an error)
                if (!skipLogging || context.Response.StatusCode >= 400)
                {
                    _logger.LogInformation("Response {RequestId}: {StatusCode} in {ElapsedMilliseconds}ms",
                        requestId,
                        context.Response.StatusCode,
                        stopwatch.ElapsedMilliseconds);
                }

                // Log slow requests (always log these regardless of skip rules)
                if (stopwatch.ElapsedMilliseconds > 5000) // 5 seconds
                {
                    _logger.LogWarning("Slow request {RequestId}: {Method} {Path} took {ElapsedMilliseconds}ms",
                        requestId,
                        context.Request.Method,
                        context.Request.Path,
                        stopwatch.ElapsedMilliseconds);
                }
            }
        }

        private static bool ShouldSkipLogging(PathString path)
        {
            var pathValue = path.Value?.ToLowerInvariant();
            
            // Skip logging for static files and common noisy requests
            return pathValue switch
            {
                "/favicon.ico" => true,
                "/robots.txt" => true,
                "/sitemap.xml" => true,
                _ when pathValue?.EndsWith(".css") == true => true,
                _ when pathValue?.EndsWith(".js") == true => true,
                _ when pathValue?.EndsWith(".png") == true => true,
                _ when pathValue?.EndsWith(".jpg") == true => true,
                _ when pathValue?.EndsWith(".jpeg") == true => true,
                _ when pathValue?.EndsWith(".gif") == true => true,
                _ when pathValue?.EndsWith(".ico") == true => true,
                _ when pathValue?.EndsWith(".svg") == true => true,
                _ when pathValue?.EndsWith(".woff") == true => true,
                _ when pathValue?.EndsWith(".woff2") == true => true,
                _ when pathValue?.EndsWith(".ttf") == true => true,
                _ when pathValue?.EndsWith(".eot") == true => true,
                _ when pathValue?.Contains("/swagger-ui/") == true => true,
                _ => false
            };
        }
    }
}
