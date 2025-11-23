using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using MinimalCQRS.Commands;
using MinimalCQRS.Execution;
using MinimalCQRS.Queries;
using Xunit;

namespace MinimalCQRS.Tests;

public class DispatcherTests
{

    // ------------------------------
    // COMMAND WITHOUT RETURN
    // ------------------------------
    [Fact]
    public async Task SendAsync_VoidCommand_Should_Invoke_Handler()
    {
        var services = new ServiceCollection();
        services.AddScoped<IDispatcher, Dispatcher>();
        services.AddScoped<ICommandHandler<TestLogCommand>, TestLogCommandHandler>();

        var provider = services.BuildServiceProvider();

        using var scope = provider.CreateScope();
        var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

        TestLogCommandHandler.LastMessage = null;

        await dispatcher.SendAsync(new TestLogCommand { Message = "Hello" });

        Assert.Equal("Hello", TestLogCommandHandler.LastMessage);
    }

    // ------------------------------
    // COMMAND WITH RETURN
    // ------------------------------
    [Fact]
    public async Task SendAsync_CommandWithReturn_Should_Return_Id()
    {
        var services = new ServiceCollection();
        services.AddScoped<IDispatcher, Dispatcher>();
        services.AddScoped<ICommandHandler<TestCreateItemCommand, int>, TestCreateItemHandler>();

        var provider = services.BuildServiceProvider();

        using var scope = provider.CreateScope();
        var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

        var id = await dispatcher.SendAsync(new TestCreateItemCommand { Name = "ABC" });

        Assert.Equal(42, id);
    }

    // ------------------------------
    // QUERY
    // ------------------------------
    [Fact]
    public async Task QueryAsync_Should_Return_Query_Result()
    {
        var services = new ServiceCollection();
        services.AddScoped<IDispatcher, Dispatcher>();
        services.AddScoped<IQueryHandler<TestGetItemQuery, string>, TestGetItemHandler>();

        var provider = services.BuildServiceProvider();

        using var scope = provider.CreateScope();
        var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();

        var result = await dispatcher.QueryAsync(new TestGetItemQuery { Id = 5 });

        Assert.Equal("Item-5", result);
    }

    // ------------------------------
    // TEST TYPES
    // ------------------------------

    // COMMAND WITHOUT RETURN
    private sealed class TestLogCommand : ICommand
    {
        public string Message { get; init; } = string.Empty;
    }

    private sealed class TestLogCommandHandler : ICommandHandler<TestLogCommand>
    {
        public static string? LastMessage { get; set; }

        public Task HandleAsync(TestLogCommand cmd, CancellationToken ct = default)
        {
            LastMessage = cmd.Message;
            return Task.CompletedTask;
        }
    }

    // COMMAND WITH RETURN
    private sealed class TestCreateItemCommand : ICommand<int>
    {
        public string Name { get; init; } = string.Empty;
    }

    private sealed class TestCreateItemHandler : ICommandHandler<TestCreateItemCommand, int>
    {
        public Task<int> HandleAsync(TestCreateItemCommand cmd, CancellationToken ct = default)
        {
            return Task.FromResult(42);
        }
    }

    // QUERY
    private sealed class TestGetItemQuery : IQuery<string>
    {
        public int Id { get; init; }
    }

    private sealed class TestGetItemHandler : IQueryHandler<TestGetItemQuery, string>
    {
        public Task<string> HandleAsync(TestGetItemQuery query, CancellationToken ct = default)
        {
            return Task.FromResult($"Item-{query.Id}");
        }
    }
}
