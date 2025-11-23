using Microsoft.Extensions.DependencyInjection;
using MinimalCQRS.Commands;
using MinimalCQRS.Execution;
using MinimalCQRS.Queries;
// Logs (no return)
using MinimalCQRS.Sample.Api.Features.Logs.Create;
// Users (with return + query)
using MinimalCQRS.Sample.Api.Features.Users.Create;
using MinimalCQRS.Sample.Api.Features.Users.Get;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

// Dispatcher must be scoped because handlers are scoped
services.AddScoped<IDispatcher, Dispatcher>();

// Commands WITHOUT return
services.AddScoped<ICommandHandler<CreateLogCommand>, CreateLogHandler>();

// Commands WITH return (returning int)
services.AddScoped<ICommandHandler<CreateUserCommand, int>, CreateUserHandler>();

// Queries
services.AddScoped<IQueryHandler<GetUserQuery, UserDto>, GetUserHandler>();

var app = builder.Build();

// Vertical slice endpoints
app.MapLogEndpoints();
app.MapUserCreateEndpoints();
app.MapUserGetEndpoints();

app.Run();
