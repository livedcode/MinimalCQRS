using MinimalCQRS.Commands;

namespace MinimalCQRS.Tests.Doubles;

public sealed class AddHandler : ICommandHandler<AddCommand, int>
{
    public Task<int> HandleAsync(AddCommand command, CancellationToken ct)
        => Task.FromResult(command.A + command.B);
}
