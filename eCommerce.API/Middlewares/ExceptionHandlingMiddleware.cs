using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Middlewares;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _env;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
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
            _logger.LogError(ex, "Unhandled exception for {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            if (context.Response.HasStarted)
            {
                throw;
            }

            await WriteProblemResponseAsync(context, ex);
        }
    }

    private async Task WriteProblemResponseAsync(HttpContext context, Exception ex)
    {
        context.Response.StatusCode = (int)MapToStatusCode(ex);
        context.Response.ContentType = "application/problem+json";

        var problem = new ProblemDetails
        {
            Title = "An error occurred while processing your request.",
            Status = context.Response.StatusCode,
            Instance = context.Request.Path
        };

        if (_env.IsDevelopment())
        {
            problem.Detail = ex.ToString();
            problem.Extensions["traceId"] = context.TraceIdentifier;
        }

        await context.Response.WriteAsync(JsonSerializer.Serialize(problem, JsonOptions));
    }

    private static HttpStatusCode MapToStatusCode(Exception ex) => ex switch
    {
        ArgumentException or ArgumentNullException or FormatException
            => HttpStatusCode.BadRequest,
        UnauthorizedAccessException
            => HttpStatusCode.Unauthorized,
        KeyNotFoundException
            => HttpStatusCode.NotFound,
        _ => HttpStatusCode.InternalServerError
    };
}

public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder app)
        => app.UseMiddleware<ExceptionHandlingMiddleware>();
}
