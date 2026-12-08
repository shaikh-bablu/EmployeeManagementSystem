using EMS.API.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Net;
using System.Text.Json;

namespace EMS.API.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private readonly IHostEnvironment _env;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger,
            IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // If the response has already started, we can't rewrite it.
            if (context.Response.HasStarted)
            {
                _logger.LogWarning(exception,
                    "Exception occurred after response started. TraceId: {TraceId}",
                    context.TraceIdentifier);
                return;
            }

            var problem = BuildProblemDetails(context, exception);

            // Map status code → level of logging
            if (problem.Status >= 500)
            {
                _logger.LogError(exception,
                    "Unhandled exception. TraceId: {TraceId}, Path: {Path}",
                    context.TraceIdentifier, context.Request.Path);
            }
            else
            {
                _logger.LogWarning(
                    "Handled exception ({StatusCode}): {Message}. TraceId: {TraceId}, Path: {Path}",
                    problem.Status, exception.Message, context.TraceIdentifier, context.Request.Path);
            }

            context.Response.Clear();
            context.Response.StatusCode = problem.Status ?? (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/problem+json";

            if (problem.Status == StatusCodes.Status401Unauthorized)
                context.Response.Headers.Append("WWW-Authenticate", "Bearer");

            await context.Response.WriteAsync(JsonSerializer.Serialize(problem, JsonOptions));
        }

        private ProblemDetails BuildProblemDetails(HttpContext context, Exception exception)
        {
            var traceId = Activity.Current?.Id ?? context.TraceIdentifier;

            ProblemDetails problem = exception switch
            {
                // -------- Known application exceptions --------
                NotFoundException nf => new ProblemDetails
                {
                    Status = nf.StatusCode,
                    Title = "Not Found",
                    Detail = nf.Message,
                    Type = "https://httpstatuses.io/404"
                },
                BadRequestException br => new ProblemDetails
                {
                    Status = br.StatusCode,
                    Title = "Bad Request",
                    Detail = br.Message,
                    Type = "https://httpstatuses.io/400"
                },
                UnauthorizedException ua => new ProblemDetails
                {
                    Status = ua.StatusCode,
                    Title = "Unauthorized",
                    Detail = ua.Message,
                    Type = "https://httpstatuses.io/401"
                },
                AppException app => new ProblemDetails
                {
                    Status = app.StatusCode,
                    Title = ReasonPhraseFor(app.StatusCode),
                    Detail = app.Message,
                    Type = $"https://httpstatuses.io/{app.StatusCode}"
                },

                // -------- Known framework exceptions --------
                ArgumentNullException or ArgumentException => new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Invalid Argument",
                    Detail = _env.IsDevelopment() ? exception.Message : "Invalid request.",
                    Type = "https://httpstatuses.io/400"
                },
                UnauthorizedAccessException => new ProblemDetails
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title = "Unauthorized",
                    Detail = "You are not authorized to perform this action.",
                    Type = "https://httpstatuses.io/401"
                },
                KeyNotFoundException => new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Not Found",
                    Detail = _env.IsDevelopment() ? exception.Message : "The requested resource was not found.",
                    Type = "https://httpstatuses.io/404"
                },
                DbUpdateConcurrencyException => new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Concurrency Conflict",
                    Detail = "The record was modified by another user. Please reload and try again.",
                    Type = "https://httpstatuses.io/409"
                },
                DbUpdateException dbEx => new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Database Error",
                    Detail = _env.IsDevelopment()
                        ? dbEx.InnerException?.Message ?? dbEx.Message
                        : "A database constraint was violated.",
                    Type = "https://httpstatuses.io/409"
                },
                OperationCanceledException or TaskCanceledException => new ProblemDetails
                {
                    Status = StatusCodes.Status499ClientClosedRequest,
                    Title = "Request Cancelled",
                    Detail = "The request was cancelled by the client.",
                    Type = "https://httpstatuses.io/499"
                },

                // -------- Fallback: 500 --------
                _ => new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Internal Server Error",
                    Detail = _env.IsDevelopment()
                        ? $"{exception.GetType().Name}: {exception.Message}"
                        : "An unexpected error occurred. Please contact support with the trace ID.",
                    Type = "https://httpstatuses.io/500"
                }
            };

            // Common extensions
            problem.Instance = context.Request.Path;
            problem.Extensions["traceId"] = traceId;

            // Attach errorCode if the exception is an AppException with one
            if (exception is AppException appEx && !string.IsNullOrWhiteSpace(appEx.ErrorCode))
                problem.Extensions["errorCode"] = appEx.ErrorCode;

            // Attach field errors if present (FluentValidation bridge)
            if (exception is AppException appEx2 && appEx2.Errors is { Count: > 0 })
                problem.Extensions["errors"] = appEx2.Errors;

            // Development-only: stack trace
            if (_env.IsDevelopment())
                problem.Extensions["stackTrace"] = exception.StackTrace;

            return problem;
        }

        private static string ReasonPhraseFor(int status)
            => status switch
            {
                400 => "Bad Request",
                401 => "Unauthorized",
                403 => "Forbidden",
                404 => "Not Found",
                409 => "Conflict",
                422 => "Unprocessable Entity",
                429 => "Too Many Requests",
                499 => "Client Closed Request",
                500 => "Internal Server Error",
                503 => "Service Unavailable",
                _ => "Error"
            };
    }
}