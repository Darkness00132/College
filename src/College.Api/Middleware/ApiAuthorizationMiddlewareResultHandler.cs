using College.Api.Helpers;
using College.Application.Common.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;

namespace College.Api.Middleware;

public sealed class ApiAuthorizationMiddlewareResultHandler : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler _defaultHandler = new();

    public async Task HandleAsync(
        RequestDelegate next,
        HttpContext context,
        AuthorizationPolicy policy,
        PolicyAuthorizationResult authorizeResult)
    {
        if (authorizeResult.Forbidden)
        {
            var error = new Error(
                "Auth.Forbidden",
                "You do not have permission to access this resource.",
                ErrorType.Forbidden);

            var problem = ApiProblemFactory.Create(error, context);
            context.Response.StatusCode = problem.Status.Value;
            await context.Response.WriteAsJsonAsync(problem, context.RequestAborted);
            return;
        }

        if (authorizeResult.Challenged)
        {
            var error = new Error(
                "Auth.Unauthorized",
                "Authentication is required to access this resource.",
                ErrorType.Unauthorized);

            var problem = ApiProblemFactory.Create(error, context);
            context.Response.StatusCode = problem.Status.Value;
            await context.Response.WriteAsJsonAsync(problem, context.RequestAborted);
            return;
        }

        await _defaultHandler.HandleAsync(next, context, policy, authorizeResult);
    }
}