using MinimalCQRS.Commands;
using System;
using System.Collections.Generic;
using System.Text;

namespace MinimalCQRS.SampleConsole.Commands.WithReturn;

public sealed class CreateUserHandler : ICommandHandler<CreateUserCommand, int>
{
    private static int _nextId = 1;


    public Task<int> HandleAsync(CreateUserCommand cmd, CancellationToken ct = default)
    {
        int id = _nextId++;
        Console.WriteLine($"[RETURN COMMAND] Created user #{id} with email: {cmd.Email}");
        return Task.FromResult(id);
    }
}