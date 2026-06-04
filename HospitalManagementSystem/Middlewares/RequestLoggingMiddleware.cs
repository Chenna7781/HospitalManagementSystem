using System.Diagnostics;
using System.Text;

namespace HospitalManagementSystem.Middlewares
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            // Log request info
            var request = context.Request;
            request.EnableBuffering();

            string body = "";

            if (request.ContentLength > 0 && request.Body.CanRead)
            {
                using (var reader = new StreamReader(
                    request.Body,
                    Encoding.UTF8,
                    leaveOpen: true))
                {
                    body = await reader.ReadToEndAsync();
                    request.Body.Position = 0; // reset for next middleware
                }
            }

            _logger.LogInformation("Incoming Request: {Method} {Path} {QueryString} Body: {Body}",
                request.Method,
                request.Path,
                request.QueryString,
                body);

            // Call next middleware
            await _next(context);

            stopwatch.Stop();

            _logger.LogInformation("Response Status: {StatusCode} Time Taken: {Elapsed}ms",
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds);
        }
    }
}
