using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using QCore.QM.Clock.Interface;
using QCore.QM.Common.Exceptions;

namespace QCore.Infrastructure.ExceptionHandlers { 
    public sealed class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        private readonly IProblemDetailsService _problemDetails;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger,
            IProblemDetailsService problemDetails)
        {
            _logger = logger;
            _problemDetails = problemDetails;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            // 1) Log with correlation
            _logger.LogError(exception, "Unhandled exception. TraceId: {TraceId}", httpContext.TraceIdentifier);

            // 2) Map exception → HTTP status + title/type
            var (status, title) = exception switch
            {
                KeyNotFoundException => (StatusCodes.Status404NotFound, "Resource Not Found"),
                ArgumentException => (StatusCodes.Status400BadRequest, "Invalid Request"),
                ForbiddenAccessException => (StatusCodes.Status403Forbidden, "Forbidden Request"),

                OtpInvalidatedException => (StatusCodes.Status410Gone, "Otp Invalidated"),
                OtpExpiredException => (StatusCodes.Status410Gone, "Otp Expired"),
                OtpExceedsMaxTriesException => (StatusCodes.Status410Gone, "Otp Exceeded Max Tries"),

                _ => (StatusCodes.Status500InternalServerError, "Server Error")
            };
            httpContext.Response.StatusCode = status;   

            // 3) Build ProblemDetails
            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Type = exception.GetType().Name,
                Detail = exception.Message ?? "An error has occured.",
                Instance = httpContext.Request.Path
            };

            // 4) Enrich universally useful metadata
            problem.Extensions["traceId"] = httpContext.TraceIdentifier;
            problem.Extensions["timestamp"] = DateTime.Now;

            // 5) Write response
            await _problemDetails.WriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problem,
            });

            // Tell the pipeline we handled it
            return true;
        }
    }
}
