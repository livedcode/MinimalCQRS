using MinimalCQRS.Execution;

namespace MinimalCQRS.Sample.Api.Features.Users.Create;

public static class Endpoint
{
    public static void MapUserCreateEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/users", async (CreateUserCommand cmd, IDispatcher dispatcher) =>
        {
            int id = await dispatcher.SendAsync(cmd);
            return Results.Ok(new { Id = id, Message = "User created." });
        });
    }
}