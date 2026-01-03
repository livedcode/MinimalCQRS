using System;
using MinimalCQRS.Commands;

namespace MinimalCQRS.SampleConsole.Commands.NoReturn;

public sealed class ConsoleCreateLogCommand : ICommand
{
    public string Message { get; init; } = string.Empty;
}