using MinimalCQRS.Queries;

namespace MinimalCQRS.Tests.Doubles;

public sealed class GetGreetingHandler : IQueryHandler<GetGreetingQuery, string>
{
    public Task<string> HandleAsync(GetGreetingQuery query, CancellationToken ct)
        => Task.FromResult($"Hello, {query.Name}!");
}
