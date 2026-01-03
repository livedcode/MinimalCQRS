using MinimalCQRS.Commands;

namespace MinimalCQRS.Tests.Doubles;

public sealed class PingCommand : ICommand
{
    public string Message { get; init; } = "ping";
}
