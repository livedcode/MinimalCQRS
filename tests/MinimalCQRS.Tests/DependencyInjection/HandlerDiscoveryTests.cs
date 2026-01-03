using Microsoft.Extensions.DependencyInjection;
using MinimalCQRS.Commands;
using MinimalCQRS.DependencyInjection;
using MinimalCQRS.Execution;
using MinimalCQRS.Queries;


namespace MinimalCQRS.Tests.DependencyInjection;
public sealed class HandlerDiscoveryTests
{
    [Fact]
    public void AddMinimalCqrs_registers_dispatcher()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddMinimalCqrs(typeof(HandlerDiscoveryTests).Assembly);
        var provider = services.BuildServiceProvider();

        // Assert
        var dispatcher = provider.GetService<IDispatcher>();
        Assert.NotNull(dispatcher);
    }

    [Fact]
    public void AddMinimalCqrs_discovers_command_handler_without_return()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddMinimalCqrs(typeof(TestVoidCommandHandler).Assembly);
        var provider = services.BuildServiceProvider();

        // Assert
        var handler = provider.GetService<ICommandHandler<TestVoidCommand>>();
        Assert.NotNull(handler);
    }

    [Fact]
    public void AddMinimalCqrs_discovers_command_handler_with_return()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddMinimalCqrs(typeof(TestResultCommandHandler).Assembly);
        var provider = services.BuildServiceProvider();

        // Assert
        var handler = provider.GetService<ICommandHandler<TestResultCommand, int>>();
        Assert.NotNull(handler);
    }

    [Fact]
    public void AddMinimalCqrs_discovers_query_handler()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddMinimalCqrs(typeof(TestQueryHandler).Assembly);
        var provider = services.BuildServiceProvider();

        // Assert
        var handler = provider.GetService<IQueryHandler<TestQuery, string>>();
        Assert.NotNull(handler);
    }

    // ------------------------
    // Test types (local)
    // ------------------------

    private sealed class TestVoidCommand : ICommand
    {
        public string Value { get; init; } = string.Empty;
    }

    private sealed class TestVoidCommandHandler
        : ICommandHandler<TestVoidCommand>
    {
        public Task HandleAsync(TestVoidCommand command, CancellationToken ct = default)
            => Task.CompletedTask;
    }

    private sealed class TestResultCommand : ICommand<int>
    {
        public int Input { get; init; }
    }

    private sealed class TestResultCommandHandler
        : ICommandHandler<TestResultCommand, int>
    {
        public Task<int> HandleAsync(TestResultCommand command, CancellationToken ct = default)
            => Task.FromResult(command.Input);
    }

    private sealed class TestQuery : IQuery<string>
    {
        public int Id { get; init; }
    }

    private sealed class TestQueryHandler
        : IQueryHandler<TestQuery, string>
    {
        public Task<string> HandleAsync(TestQuery query, CancellationToken ct = default)
            => Task.FromResult($"Value-{query.Id}");
    }
}