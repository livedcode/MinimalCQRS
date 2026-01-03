using MinimalCQRS.DependencyInjection;
using MinimalCQRS.Sample.Api.Middleware;

// Logs (no return)
using MinimalCQRS.Sample.Api.Features.Logs.Create;

// Users (with return + query)
using MinimalCQRS.Sample.Api.Features.Users.Create;
using MinimalCQRS.Sample.Api.Features.Users.Get;

// Validation services
using MinimalCQRS.Sample.Api.Validation;
using MinimalCQRS.Sample.Api.Features;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

// ? Register domain / infrastructure services FIRST
services.AddScoped<IEmailValidator, RfcEmailValidator>();

// ? Register MinimalCQRS (handlers, queries, validators)
builder.Services.AddMinimalCqrs(typeof(ApiFeatureAssemblyMarker).Assembly);

var app = builder.Build();

// Global exception handling
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Vertical slice endpoints
app.MapLogCreateEndpoints();
app.MapUserCreateEndpoints();
app.MapUserGetEndpoints();

app.Run();

// Required for WebApplicationFactory<Program> in integration tests.
public partial class Program { }
