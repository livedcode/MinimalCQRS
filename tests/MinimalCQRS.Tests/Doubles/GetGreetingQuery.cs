using MinimalCQRS.Queries;

namespace MinimalCQRS.Tests.Doubles;

public sealed class GetGreetingQuery : IQuery<string>
{
    public string Name { get; init; } = "world";
}
