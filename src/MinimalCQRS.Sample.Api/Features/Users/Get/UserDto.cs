namespace MinimalCQRS.Sample.Api.Features.Users.Get;

public sealed class UserDto
{
    public int UserId { get; init; }
    public string Email { get; init; } = string.Empty;
}