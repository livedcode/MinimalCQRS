using MinimalCQRS.Commands;

namespace MinimalCQRS.Sample.Api.Features.Users.Create;

public sealed class CreateUserCommand : ICommand<int>
{
    public string Email { get; init; } = string.Empty;
}