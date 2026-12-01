using Asp.Versioning;
using College.Api.Helpers;
using College.Api.Middleware;
using College.Application.Common.Results;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using Serilog;

namespace College.Api;

public static class DependencyInjection
{
    private static string[] supportedVersions = ["1.0"];
    public static IServiceCollection AddApi(
        this IServiceCollection services,
        IConfiguration config)
    {
        services.AddProblemDetails();

        services.AddSerilog(
            (services, configuration) => 
            {
                configuration
                    .ReadFrom.Configuration(config)
                    .ReadFrom.Services(services)
                    .Enrich.FromLogContext()
                    .WriteTo.Console();
            }
        );
        
        services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1, 0);
        })
        .AddMvc()
        .AddApiExplorer(options => options.SubstituteApiVersionInUrl = true);

        services
            .AddControllers()
            .ConfigureApiBehaviorOptions(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

                var problem = ApiProblemFactory.CreateValidation(errors, context.HttpContext);
                return new BadRequestObjectResult(problem);
            };
        });

        services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
        {
            options.Events ??= new JwtBearerEvents();

            var existingOnChallenge = options.Events.OnChallenge;
            options.Events.OnChallenge = async context =>
            {
                if (existingOnChallenge is not null)
                    await existingOnChallenge(context);

                context.HandleResponse();
                if (context.Response.HasStarted)
                    return;

                var error = new Error(
                    "Auth.Unauthorized",
                    "Authentication is required to access this resource.",
                    ErrorType.Unauthorized);

                var problem = ApiProblemFactory.Create(error, context.HttpContext);
                context.Response.StatusCode = problem.Status!.Value;
                await context.Response.WriteAsJsonAsync(problem, context.HttpContext.RequestAborted);
            };
        });

        services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
        {
            options.Events.OnChallenge = async context =>
            {
                context.HandleResponse();
                if (context.Response.HasStarted)
                    return;

                var error = new Error(
                    "Auth.Unauthorized",
                    "Authentication is required to access this resource.",
                    ErrorType.Unauthorized);

                var problem = ApiProblemFactory.Create(error, context.HttpContext);
                context.Response.StatusCode = problem.Status!.Value;
                await context.Response.WriteAsJsonAsync(problem, context.HttpContext.RequestAborted);
            };
        });

        services.AddAuthorization();

        services.AddSingleton<IAuthorizationMiddlewareResultHandler, ApiAuthorizationMiddlewareResultHandler>();
        services.AddExceptionHandler<GlobalExceptionHandler>();

        foreach (var version in supportedVersions)
        {
            services.AddOpenApi(version, options =>
            {
                options.AddDocumentTransformer((document, _, _) =>
                {
                    document.Components ??= new OpenApiComponents();
                    document.Components.SecuritySchemes ??=
                        new Dictionary<string, IOpenApiSecurityScheme>();

                    document.Components.SecuritySchemes["Bearer"] =
                        new OpenApiSecurityScheme
                        {
                            Type = SecuritySchemeType.Http,
                            Scheme = "bearer",
                            BearerFormat = "JWT"
                        };

                    return Task.CompletedTask;
                });
            });
        }

        return services;
    }

    public static WebApplication MapApiDocumentation(
        this WebApplication app,
        IConfiguration config)
    {
        app.MapOpenApi();

        app.MapScalarApiReference(options =>
        options
            .WithTitle("College API")
            .AddDocuments(supportedVersions));

        return app;
    }
}
