using Microsoft.AspNetCore.Mvc;

namespace Practica4.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception processing request.");

                if (context.Response.HasStarted)
                    throw;

                var (status, title, detail) = MapException(ex);

                var problem = new ProblemDetails
                {
                    Type = $"https://httpstatuses.io/{status}",
                    Title = title,
                    Status = status,
                    Detail = detail,
                    Instance = context.Request.Path
                };

                problem.Extensions["traceId"] = context.TraceIdentifier;

                context.Response.Clear();
                context.Response.StatusCode = status;
                context.Response.ContentType = "application/problem+json";

                await context.Response.WriteAsJsonAsync(problem);
            }
        }

        private static (int status, string title, string detail) MapException(Exception ex)
        {
            return ex switch
            {
                ArgumentNullException =>
                    (
                        StatusCodes.Status400BadRequest,
                        "Invalid request.",
                        ex.Message
                    ),

                ArgumentException =>
                    (
                        StatusCodes.Status400BadRequest,
                        "Invalid request.",
                        ex.Message
                    ),

                KeyNotFoundException =>
                    (
                        StatusCodes.Status404NotFound,
                        "Resource not found.",
                        ex.Message
                    ),

                InvalidOperationException =>
                    (
                        StatusCodes.Status409Conflict,
                        "Conflict.",
                        ex.Message
                    ),

                UnauthorizedAccessException =>
                    (
                        StatusCodes.Status401Unauthorized,
                        "Unauthorized.",
                        "Authentication required or failed."
                    ),

                System.Security.SecurityException =>
                    (
                        StatusCodes.Status403Forbidden,
                        "Forbidden.",
                        "You do not have permission to perform this action."
                    ),

                _ =>
                    (
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred.",
                        "An internal error occurred while processing the request."
                    )
            };
        }
    }
}