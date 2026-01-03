using Microsoft.Extensions.DependencyInjection;
using MinimalCQRS.Commands;
using MinimalCQRS.Queries;
using MinimalCQRS.Validation;
using System.Reflection;


namespace MinimalCQRS.Execution;

public sealed class Dispatcher : IDispatcher
{
    private readonly IServiceScopeFactory _scopeFactory;

    public Dispatcher(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory
            ?? throw new ArgumentNullException(nameof(scopeFactory));
    }

    // ----------------------------------------------------
    // COMMANDS WITHOUT RESULT
    // ----------------------------------------------------
    public async Task SendAsync(ICommand command, CancellationToken ct = default)
    {
        if (command is null)
            throw new ArgumentNullException(nameof(command));

        using var scope = _scopeFactory.CreateScope();
        var services = scope.ServiceProvider;

        ValidateCommand(command, services);

        var commandType = command.GetType();
        var handlerType = typeof(ICommandHandler<>).MakeGenericType(commandType);

        var handler = services.GetRequiredService(handlerType);

        var method = handlerType.GetMethod("HandleAsync", BindingFlags.Public | BindingFlags.Instance)
                     ?? throw new InvalidOperationException(
                         $"HandleAsync not found in handler {handlerType.FullName}");

        var task = (Task)method.Invoke(handler, new object[] { command, ct })!;
        await task;
    }

    // ----------------------------------------------------
    // COMMANDS WITH RESULT
    // ----------------------------------------------------
    public async Task<TResult> SendAsync<TResult>(
        ICommand<TResult> command,
        CancellationToken ct = default)
    {
        if (command is null)
            throw new ArgumentNullException(nameof(command));

        using var scope = _scopeFactory.CreateScope();
        var services = scope.ServiceProvider;

        ValidateCommand(command, services);

        var commandType = command.GetType();
        var handlerType = typeof(ICommandHandler<,>)
            .MakeGenericType(commandType, typeof(TResult));

        var handler = services.GetRequiredService(handlerType);

        var method = handlerType.GetMethod("HandleAsync", BindingFlags.Public | BindingFlags.Instance)
                     ?? throw new InvalidOperationException(
                         $"HandleAsync not found in handler {handlerType.FullName}");

        var task = (Task<TResult>)method.Invoke(handler, new object[] { command, ct })!;
        return await task;
    }

    // ----------------------------------------------------
    // QUERIES (NO VALIDATION)
    // ----------------------------------------------------
    public async Task<TResult> QueryAsync<TResult>(
        IQuery<TResult> query,
        CancellationToken ct = default)
    {
        if (query is null)
            throw new ArgumentNullException(nameof(query));

        using var scope = _scopeFactory.CreateScope();
        var services = scope.ServiceProvider;

        var queryType = query.GetType();
        var handlerType = typeof(IQueryHandler<,>)
            .MakeGenericType(queryType, typeof(TResult));

        var handler = services.GetRequiredService(handlerType);

        var method = handlerType.GetMethod("HandleAsync", BindingFlags.Public | BindingFlags.Instance)
                     ?? throw new InvalidOperationException(
                         $"HandleAsync not found in handler {handlerType.FullName}");

        var task = (Task<TResult>)method.Invoke(handler, new object[] { query, ct })!;
        return await task;
    }

    // ----------------------------------------------------
    // VALIDATION (COMMANDS ONLY)
    // ----------------------------------------------------
    private static void ValidateCommand(object command, IServiceProvider services)
    {
        var commandType = command.GetType();
        var validatorType = typeof(ICommandValidator<>).MakeGenericType(commandType);
        var validateMethod = validatorType.GetMethod("Validate");

        if (validateMethod is null)
            return;

        var validators = services.GetServices(validatorType).Cast<object>().ToList();

        if (validators.Count == 0)
            return;

        var errors = new List<string>();

        foreach (var validator in validators)
        {
            var result = validateMethod.Invoke(validator, new[] { command });

            if (result is IEnumerable<string> validationErrors)
                errors.AddRange(validationErrors);
        }

        if (errors.Count > 0)
            throw new CommandValidationException(errors);
    }
}
