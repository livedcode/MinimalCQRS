using MinimalCQRS.Commands;
using System;
using System.Collections.Generic;
using System.Text;

namespace MinimalCQRS.SampleConsole.Commands.WithReturn;

public sealed class CreateUserCommand : ICommand<int>
{
    public string Email { get; init; } = string.Empty;
}