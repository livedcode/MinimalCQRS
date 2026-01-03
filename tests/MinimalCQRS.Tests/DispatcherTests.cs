using Microsoft.Extensions.DependencyInjection;
using MinimalCQRS.DependencyInjection;
using MinimalCQRS.Execution;
using MinimalCQRS.Validation;
using MinimalCQRS.Tests.Doubles;

namespace MinimalCQRS.Tests;

public sealed class DispatcherTests
{
    [Fact]
    public async Task SendAsync_NoResult_InvokesHandler()
    {
        var services = new ServiceCollection();
        services.AddMinimalCqrs(typeof(TestMarker).Assembly);

        await using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

        PingHandler.CallCount = 0;
        await dispatcher.SendAsync(new PingCommand { Message = "hi" });

        Assert.Equal(1, PingHandler.CallCount);
    }

    [Fact]
    public async Task SendAsync_WithResult_ReturnsExpectedResult()
    {
        var services = new ServiceCollection();
        services.AddMinimalCqrs(typeof(TestMarker).Assembly);

        await using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

        var sum = await dispatcher.SendAsync(new AddCommand { A = 2, B = 3 });
        Assert.Equal(5, sum);
    }

    [Fact]
    public async Task SendAsync_InvalidCommand_ThrowsCommandValidationException_AndDoesNotInvokeHandler()
    {
        var services = new ServiceCollection();
        services.AddMinimalCqrs(typeof(TestMarker).Assembly);

        await using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

        FailingHandler.CallCount = 0;

        var ex = await Assert.ThrowsAsync<CommandValidationException>(
            () => dispatcher.SendAsync(new FailingCommand { Value = -1 }));

        Assert.Contains("Value must be >= 0.", ex.Errors);
        Assert.Contains("Second validator fired.", ex.Errors);
        Assert.True(ex.Errors.Count >= 2);

        Assert.Equal(0, FailingHandler.CallCount);
    }

    [Fact]
    public async Task QueryAsync_ReturnsExpectedResult()
    {
        var services = new ServiceCollection();
        services.AddMinimalCqrs(typeof(TestMarker).Assembly);

        await using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

        var result = await dispatcher.QueryAsync(new GetGreetingQuery { Name = "Song" });
        Assert.Equal("Hello, Song!", result);
    }

    [Fact]
    public async Task SendAsync_WithoutRegisteredHandler_Throws()
    {
        var services = new ServiceCollection();
        services.AddScoped<IDispatcher, Dispatcher>(); // only dispatcher, no scan

        await using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => dispatcher.SendAsync(new PingCommand()));

        Assert.Contains("No service for type", ex.Message);
    }
}
