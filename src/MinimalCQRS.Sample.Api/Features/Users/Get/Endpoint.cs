using MinimalCQRS.Execution;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace MinimalCQRS.Sample.Api.Features.Users.Get;

public static class Endpoint
{
    public static void MapUserGetEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/users/{id:int}", async (int id, IDispatcher dispatcher) =>
        {
            var result = await dispatcher.QueryAsync(new GetUserQuery { UserId = id });
            return Results.Ok(result);
        });
    }
}