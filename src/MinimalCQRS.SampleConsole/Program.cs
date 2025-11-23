using Microsoft.Extensions.DependencyInjection;
using MinimalCQRS.Execution;
using MinimalCQRS.Commands;
using MinimalCQRS.Queries;
using MinimalCQRS.SampleConsole.Commands.NoReturn;
using MinimalCQRS.SampleConsole.Commands.WithReturn;
using MinimalCQRS.SampleConsole.Queries;
using MinimalCQRS.SampleConsole.Models;


var services = new ServiceCollection();


services.AddScoped<IDispatcher, Dispatcher>();


// Commands without return
services.AddScoped<ICommandHandler<CreateLogCommand>, CreateLogHandler>();


// Commands with return (return int ID)
services.AddScoped<ICommandHandler<CreateUserCommand, int>, CreateUserHandler>();


// Queries
services.AddScoped<IQueryHandler<GetUserQuery, UserDto>, GetUserHandler>();


var provider = services.BuildServiceProvider();
using var scope = provider.CreateScope();
var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();


Console.WriteLine("=== Console Sample ===");


// Execute command WITHOUT return
await dispatcher.SendAsync(new CreateLogCommand { Message = "Hello from log command" });


// Execute command WITH return
int newId = await dispatcher.SendAsync(new CreateUserCommand { Email = "demo@example.com" });
Console.WriteLine($"[RESULT] New user ID: {newId}");


// Query user
var user = await dispatcher.QueryAsync(new GetUserQuery { UserId = newId });
Console.WriteLine($"[QUERY] User {user.UserId}, Email={user.Email}");

Console.ReadKey();