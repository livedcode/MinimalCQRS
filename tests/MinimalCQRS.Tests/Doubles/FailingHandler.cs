using MinimalCQRS.Commands;

namespace MinimalCQRS.Tests.Doubles;

public sealed class FailingHandler : ICommandHandler<FailingCommand, int>
{
    public static int CallCount;

    public Task<int> HandleAsync(FailingCommand command, CancellationToken ct)
    {
        CallCount++;
        return Task.FromResult(command.Value);
    }
}
