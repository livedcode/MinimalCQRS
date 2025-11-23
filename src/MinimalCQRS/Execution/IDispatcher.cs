using MinimalCQRS.Commands;
using MinimalCQRS.Queries;


namespace MinimalCQRS.Execution;

public interface IDispatcher
{
    // Commands without result
    Task SendAsync(ICommand command, CancellationToken ct = default);

    // Commands with result (e.g., return new ID)
    Task<TResult> SendAsync<TResult>(ICommand<TResult> command, CancellationToken ct = default);

    // Queries
    Task<TResult> QueryAsync<TResult>(IQuery<TResult> query, CancellationToken ct = default);
}
