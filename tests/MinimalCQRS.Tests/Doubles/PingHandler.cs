using MinimalCQRS.Commands;

namespace MinimalCQRS.Tests.Doubles;

public sealed class PingHandler : ICommandHandler<PingCommand>
{
    public static int CallCount;

    public Task HandleAsync(PingCommand command, CancellationToken ct)
    {
        CallCount++;
        return Task.CompletedTask;
    }
}
