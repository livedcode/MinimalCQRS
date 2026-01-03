using System.Net;
using System.Text.Json;
using MinimalCQRS.Validation;

namespace MinimalCQRS.Sample.Api.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (BadHttpRequestException ex)
        {
            // 🔹 Model binding / request errors
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            context.Response.ContentType = "application/json";

            var response = new
            {
                errors = new[] { ex.Message }
            };

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response));
        }
        catch (CommandValidationException ex)
        {
            // 🔹 CQRS validation errors
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            context.Response.ContentType = "application/json";

            var response = new
            {
                errors = ex.Errors
            };

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response));
        }
    }
}
