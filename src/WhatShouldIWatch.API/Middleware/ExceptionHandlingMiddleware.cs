using System.Diagnostics;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WhatShouldIWatch.Application.Common;

namespace WhatShouldIWatch.API.Middleware;

/// <summary>
/// Turns every unhandled exception into an RFC 7807 ProblemDetails response with a trace id that matches the log.
/// Internal details are never sent to the client.
/// </summary>
public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // Client went away; nothing to send.
        }
        catch (Exception ex)
        {
            await HandleAsync(context, ex);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception ex)
    {
        var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
        var (status, title, detail) = ex switch
        {
            ValidationFailedException => (StatusCodes.Status400BadRequest, "Validation failed", ex.Message),
            ValidationException => (StatusCodes.Status400BadRequest, "Validation failed", "One or more validation errors occurred."),
            NotFoundException => (StatusCodes.Status404NotFound, "Not found", ex.Message),
            ConflictException => (StatusCodes.Status409Conflict, "Conflict", ex.Message),
            ForbiddenException => (StatusCodes.Status403Forbidden, "Forbidden", ex.Message),
            ExternalServiceException ext when ext.StatusCode == 429 => (StatusCodes.Status503ServiceUnavailable, "Content provider busy", ext.Message),
            ExternalServiceException ext => (StatusCodes.Status502BadGateway, "Content provider error", ext.Message),
            _ when IsDatabaseUnavailable(ex) => (StatusCodes.Status503ServiceUnavailable, "Database unavailable", "Your data can't be reached right now. Please try again shortly."),
            _ => (StatusCodes.Status500InternalServerError, "Unexpected error", "Something went wrong. Please try again."),
        };

        if (status >= 500) logger.LogError(ex, "Request {Method} {Path} failed ({TraceId})", context.Request.Method, context.Request.Path, traceId);
        else logger.LogInformation("Request {Method} {Path} returned {Status}: {Message}", context.Request.Method, context.Request.Path, status, ex.Message);

        if (context.Response.HasStarted) return;

        var problem = new ProblemDetails { Status = status, Title = title, Detail = detail, Instance = context.Request.Path };
        problem.Extensions["traceId"] = traceId;
        if (ex is ValidationFailedException vfe) problem.Extensions["errors"] = vfe.Errors;
        if (ex is ValidationException fve)
        {
            problem.Extensions["errors"] = fve.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
        }

        context.Response.Clear();
        if (status == StatusCodes.Status503ServiceUnavailable) context.Response.Headers.RetryAfter = "30";
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json";
        await context.Response.WriteAsJsonAsync(problem, problem.GetType(), options: null, contentType: "application/problem+json");
    }

    private static bool IsDatabaseUnavailable(Exception ex)
    {
        for (var e = ex; e is not null; e = e.InnerException)
        {
            if (e is Microsoft.EntityFrameworkCore.Storage.RetryLimitExceededException or Microsoft.Data.SqlClient.SqlException)
                return true;
        }
        return false;
    }
}
