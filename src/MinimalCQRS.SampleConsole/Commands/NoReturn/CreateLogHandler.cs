using System;
using System.Threading;
using System.Threading.Tasks;
using MinimalCQRS.Commands;

namespace MinimalCQRS.SampleConsole.Commands.NoReturn;

public sealed class CreateLogHandler : ICommandHandler<ConsoleCreateLogCommand>
{
    public Task HandleAsync(ConsoleCreateLogCommand cmd, CancellationToken ct = default)
    {
        Console.WriteLine($"[NO RETURN COMMAND] Log: {cmd.Message}");
        return Task.CompletedTask;
    }
}