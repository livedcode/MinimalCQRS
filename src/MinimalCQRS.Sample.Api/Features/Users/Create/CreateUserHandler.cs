using Microsoft.AspNetCore.Mvc;
using MinimalCQRS.Commands;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace MinimalCQRS.Sample.Api.Features.Users.Create;

public sealed class CreateUserHandler : ICommandHandler<CreateUserCommand, int>
{
    private static int _nextId = 100;

    public Task<int> HandleAsync([FromBody]CreateUserCommand cmd, CancellationToken ct = default)
    {
        int id = _nextId++;

        Console.WriteLine($"[API COMMAND (RETURN ID)] Created user #{id} with email: {cmd.Email}");

        return Task.FromResult(id);
    }
}