using College.Application.Common.Results;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace College.Api.Helpers;

public static class ApiProblemFactory
{
    public static ProblemDetails Create(
        Error error,
        HttpContext? httpContext = null)
    {
        var (statusCode, title) = GetStatusAndTitle(error.Type);

        var problem = new ProblemDetails
        {
            Type = error.Type.ToString(),
            Title = title,
            Status = statusCode,
            Detail = error.Description,
            Instance = httpContext?.Request.Path,
        };

        AddExtensions(problem, error.Code, error.Type.ToString(), httpContext);
        return problem;
    }

    public static ProblemDetails CreateValidation(
        IDictionary<string, string[]> errors,
        HttpContext? httpContext = null)
    {
        var problem = new ValidationProblemDetails(errors)
        {
            Type = nameof(ErrorType.Validation),
            Title = "The request is invalid.",
            Status = StatusCodes.Status400BadRequest,
            Detail = "One or more validation errors occurred.",
            Instance = httpContext?.Request.Path,
        };

        AddExtensions(problem, "Validation.Failed", nameof(ErrorType.Validation), httpContext);
        return problem;
    }

    public static ObjectResult ToActionResult(
        Error error,
        HttpContext? httpContext = null)
    {
        var problem = Create(error, httpContext);
        return new ObjectResult(problem) { StatusCode = problem.Status };
    }

    private static void AddExtensions(
        ProblemDetails problem,
        string code,
        string errorType,
        HttpContext? httpContext)
    {
        problem.Extensions["code"] = code;
        problem.Extensions["errorType"] = errorType;

        var correlationId = Activity.Current?.TraceId.ToString() ?? httpContext?.TraceIdentifier;
        if (!string.IsNullOrEmpty(correlationId))
            problem.Extensions["correlationId"] = correlationId;
    }

    private static (int StatusCode, string Title) GetStatusAndTitle(ErrorType type) => type switch
    {
        ErrorType.Validation => (StatusCodes.Status400BadRequest, "The request is invalid."),
        ErrorType.NotFound => (StatusCodes.Status404NotFound, "The requested resource was not found."),
        ErrorType.Unauthorized => (StatusCodes.Status401Unauthorized, "Authentication is required."),
        ErrorType.Forbidden => (StatusCodes.Status403Forbidden, "Access to this resource is forbidden."),
        ErrorType.Conflict => (StatusCodes.Status409Conflict, "The request conflicts with the current state."),
        ErrorType.BusinessRule => (StatusCodes.Status422UnprocessableEntity, "A business rule was violated."),
        _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred."),
    };
}