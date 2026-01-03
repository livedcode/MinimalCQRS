using Microsoft.Extensions.DependencyInjection;
using MinimalCQRS.DependencyInjection;
using MinimalCQRS.Execution;
using MinimalCQRS.Sample.Api.Features.Logs.Create;
using MinimalCQRS.Sample.Api.Features.Users.Create;
using MinimalCQRS.SampleConsole.Queries;
using MinimalCQRS.Validation;


var services = new ServiceCollection();


//services.AddScoped<IDispatcher, Dispatcher>();


//// Commands without return
//services.AddScoped<ICommandHandler<CreateLogCommand>, CreateLogHandler>();


//// Commands with return (return int ID)
//services.AddScoped<ICommandHandler<CreateUserCommand, int>, CreateUserHandler>();


//// Queries
//services.AddScoped<IQueryHandler<GetUserQuery, UserDto>, GetUserHandler>();


//var provider = services.BuildServiceProvider();
//using var scope = provider.CreateScope();
//var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

services.AddMinimalCqrs(
    typeof(CreateUserCommand).Assembly,
    typeof(CreateUserCommandValidator).Assembly
);

var provider = services.BuildServiceProvider();
using var scope = provider.CreateScope();

var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

Console.WriteLine("=== Console Sample ===");


// Execute command WITHOUT return
await dispatcher.SendAsync(new CreateLogCommand { Message = "Hello from log command" });


// Execute command WITH return
int newId = await dispatcher.SendAsync(new CreateUserCommand { Email = "demo@example.com" });
Console.WriteLine($"[RESULT] New user ID: {newId}");


// Execute command WITH return
try
{
    int newId2 = await dispatcher.SendAsync(
        new CreateUserCommand { Email = "demo" });
}
catch (CommandValidationException ex)
{
    Console.WriteLine("[VALIDATION ERROR]");
    foreach (var error in ex.Errors)
    {
        Console.WriteLine($" - {error}");
    }
}
// Query user
var user = await dispatcher.QueryAsync(new GetUserQuery { UserId = newId });
Console.WriteLine($"[QUERY] User {user.UserId}, Email={user.Email}");

Console.ReadKey();