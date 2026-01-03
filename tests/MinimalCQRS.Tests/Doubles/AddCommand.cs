using MinimalCQRS.Commands;

namespace MinimalCQRS.Tests.Doubles;

public sealed class AddCommand : ICommand<int>
{
    public int A { get; init; }
    public int B { get; init; }
}
