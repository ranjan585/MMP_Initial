using Microsoft.AspNetCore.Http;
using MMP.Core.Exceptions;
using MMP.Core.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Http;
using System.Text.Json;

namespace MMP.Infrastructure.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IExceptionLogger _exceptionLogger;

    public ExceptionHandlingMiddleware(RequestDelegate next, IExceptionLogger exceptionLogger)
    {
        _next = next;
        _exceptionLogger = exceptionLogger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            var requestContext = new Dictionary<string, object?>
            {
                ["Path"] = context.Request.Path,
                ["Method"] = context.Request.Method,
                ["RequestId"] = context.TraceIdentifier
            };

            await _exceptionLogger.LogAsync(ex, "MMP.API", requestContext);
            await WriteErrorResponseAsync(context, ex);
        }
    }

    private static async Task WriteErrorResponseAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, errorCode, message, errors) = ex switch
        {
            ValidationRuleException ve => (
                HttpStatusCode.BadRequest,
                ve.ErrorCode,
                ve.Message,
                ve.Errors),

            NotFoundException nfe => (
                HttpStatusCode.NotFound,
                nfe.ErrorCode,
                nfe.Message,
                Enumerable.Empty<string>()),

            MMPException me => (
                HttpStatusCode.InternalServerError,
                me.ErrorCode,
                me.Message,
                Enumerable.Empty<string>()),

            _ => (
                HttpStatusCode.InternalServerError,
                "UNHANDLED_ERROR",
                "An unexpected error occurred.",
                Enumerable.Empty<string>())
        };

        context.Response.StatusCode = (int)statusCode;

        var response = new
        {
            success = false,
            errorCode,
            message,
            errors,
            traceId = context.TraceIdentifier
        };

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(response,
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
    }
}