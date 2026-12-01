using College.Api.Helpers;
using College.Application.Common.Results;
using Microsoft.AspNetCore.Diagnostics;

namespace College.Api.Middleware;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    private const string InternalErrorCode = "SERVER.INTERNAL_ERROR";
    private const string InternalErrorDescription =
        "An unexpected error occurred while processing the request.";

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (httpContext.Response.HasStarted)
        {
            logger.LogError(
                exception,
                "Unhandled exception after the response started for {Method} {Path}",
                httpContext.Request.Method, httpContext.Request.Path);

            return false;
        }

        if (httpContext.RequestAborted.IsCancellationRequested)
        {
            logger.LogInformation(
                exception,
                "Request aborted by the client: {Method} {Path}",
                httpContext.Request.Method, httpContext.Request.Path);

            return true;
        }

        logger.LogError(
            exception,
            "Unhandled exception while processing {Method} {Path}",
            httpContext.Request.Method, httpContext.Request.Path);

        var error = Error.Failure(InternalErrorCode, InternalErrorDescription);
        var problem = ApiProblemFactory.Create(error, httpContext);

        httpContext.Response.StatusCode = problem.Status!.Value;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);

        return true;
    }
}