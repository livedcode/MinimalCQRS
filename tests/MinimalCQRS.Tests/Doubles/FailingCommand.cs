using MinimalCQRS.Commands;

namespace MinimalCQRS.Tests.Doubles;

public sealed class FailingCommand : ICommand<int>
{
    public int Value { get; init; }
}
