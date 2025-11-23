using MinimalCQRS.Commands;
using MinimalCQRS.Queries;
using System.Reflection;

namespace MinimalCQRS.Execution;

public sealed class Dispatcher : IDispatcher
{
    private readonly IServiceProvider _services;

    public Dispatcher(IServiceProvider services)
    {
        _services = services ?? throw new ArgumentNullException(nameof(services));
    }

    // ----------------------------------------------------
    // COMMANDS WITHOUT RESULT (ICommand)
    // ----------------------------------------------------
    public Task SendAsync(ICommand command, CancellationToken ct = default)
    {
        if (command is null)
            throw new ArgumentNullException(nameof(command));

        var commandType = command.GetType();
        var handlerType = typeof(ICommandHandler<>).MakeGenericType(commandType);

        var handler = _services.GetService(handlerType)
                   ?? throw new InvalidOperationException(
                        $"No ICommandHandler registered for {commandType.FullName}");

        var method = handlerType.GetMethod("HandleAsync", BindingFlags.Public | BindingFlags.Instance)
                     ?? throw new InvalidOperationException(
                        $"HandleAsync not found in handler {handlerType.FullName}");

        return (Task)method.Invoke(handler, new object[] { command, ct })!;
    }

    // ----------------------------------------------------
    // COMMANDS WITH RESULT (ICommand<TResult>)
    // ----------------------------------------------------
    public Task<TResult> SendAsync<TResult>(ICommand<TResult> command, CancellationToken ct = default)
    {
        if (command is null)
            throw new ArgumentNullException(nameof(command));

        var commandType = command.GetType();
        var handlerType = typeof(ICommandHandler<,>).MakeGenericType(commandType, typeof(TResult));

        var handler = _services.GetService(handlerType)
                   ?? throw new InvalidOperationException(
                        $"No ICommandHandler<{commandType.FullName}, {typeof(TResult).FullName}> registered");

        var method = handlerType.GetMethod("HandleAsync", BindingFlags.Public | BindingFlags.Instance)
                     ?? throw new InvalidOperationException(
                        $"HandleAsync not found in handler {handlerType.FullName}");

        var task = (Task)method.Invoke(handler, new object[] { command, ct })!;

        return (Task<TResult>)task;
    }

    // ----------------------------------------------------
    // QUERIES (IQuery<TResult>)
    // ----------------------------------------------------
    public Task<TResult> QueryAsync<TResult>(IQuery<TResult> query, CancellationToken ct = default)
    {
        if (query is null)
            throw new ArgumentNullException(nameof(query));

        var queryType = query.GetType();
        var handlerType = typeof(IQueryHandler<,>).MakeGenericType(queryType, typeof(TResult));

        var handler = _services.GetService(handlerType)
                   ?? throw new InvalidOperationException(
                        $"No IQueryHandler<{queryType.FullName}, {typeof(TResult).FullName}> registered");

        var method = handlerType.GetMethod("HandleAsync", BindingFlags.Public | BindingFlags.Instance)
                     ?? throw new InvalidOperationException(
                        $"HandleAsync not found in handler {handlerType.FullName}");

        var task = (Task)method.Invoke(handler, new object[] { query, ct })!;

        return (Task<TResult>)task;
    }
}