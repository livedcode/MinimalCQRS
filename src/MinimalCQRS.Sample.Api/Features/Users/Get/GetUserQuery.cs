using MinimalCQRS.Queries;

namespace MinimalCQRS.Sample.Api.Features.Users.Get;

public sealed class GetUserQuery : IQuery<UserDto>
{
    public int UserId { get; init; }
}
