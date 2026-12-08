using System.Diagnostics;

namespace EMS.API.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        // Configurable threshold for "slow request" warnings
        private static readonly TimeSpan SlowThreshold = TimeSpan.FromSeconds(2);

        public RequestLoggingMiddleware(
            RequestDelegate next,
            ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Skip noisy/irrelevant endpoints
            if (ShouldSkip(context))
            {
                await _next(context);
                return;
            }

            var stopwatch = Stopwatch.StartNew();
            var traceId = context.TraceIdentifier;
            var method = context.Request.Method;
            var path = context.Request.Path.Value;
            var queryString = context.Request.QueryString.HasValue
                ? context.Request.QueryString.Value
                : string.Empty;

            var userId = context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var userName = context.User?.Identity?.Name;

            try
            {
                await _next(context);

                stopwatch.Stop();

                var statusCode = context.Response.StatusCode;
                var elapsedMs = stopwatch.ElapsedMilliseconds;

                if (elapsedMs > SlowThreshold.TotalMilliseconds)
                {
                    _logger.LogWarning(
                        "SLOW REQUEST {Method} {Path}{Query} responded {StatusCode} in {ElapsedMs} ms (User: {User}, TraceId: {TraceId})",
                        method, path, queryString, statusCode, elapsedMs,
                        userName ?? "anonymous", traceId);
                }
                else if (statusCode >= 500)
                {
                    _logger.LogError(
                        "Request {Method} {Path}{Query} returned {StatusCode} in {ElapsedMs} ms (User: {User}, TraceId: {TraceId})",
                        method, path, queryString, statusCode, elapsedMs,
                        userName ?? "anonymous", traceId);
                }
                else if (statusCode >= 400)
                {
                    _logger.LogWarning(
                        "Request {Method} {Path}{Query} returned {StatusCode} in {ElapsedMs} ms (User: {User}, TraceId: {TraceId})",
                        method, path, queryString, statusCode, elapsedMs,
                        userName ?? "anonymous", traceId);
                }
                else
                {
                    _logger.LogInformation(
                        "HTTP {Method} {Path}{Query} => {StatusCode} in {ElapsedMs} ms (User: {User}, TraceId: {TraceId})",
                        method, path, queryString, statusCode, elapsedMs,
                        userName ?? "anonymous", traceId);
                }
            }
            catch (Exception)
            {
                // Do not re-log here — ExceptionHandlingMiddleware (above) owns
                // error logging. This middleware just propagates.
                throw;
            }
        }

        private static bool ShouldSkip(HttpContext context)
        {
            var path = context.Request.Path.Value ?? string.Empty;

            // Swagger, health probes, static assets
            return path.StartsWith("/swagger", StringComparison.OrdinalIgnoreCase)
                || path.StartsWith("/health", StringComparison.OrdinalIgnoreCase)
                || path.StartsWith("/favicon", StringComparison.OrdinalIgnoreCase)
                || path.Equals("/", StringComparison.OrdinalIgnoreCase);
        }
    }
}