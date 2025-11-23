using MinimalCQRS.Queries;
using System.Threading;
using System.Threading.Tasks;

namespace MinimalCQRS.Sample.Api.Features.Users.Get;

public sealed class GetUserHandler : IQueryHandler<GetUserQuery, UserDto>
{
    public Task<UserDto> HandleAsync(GetUserQuery query, CancellationToken ct = default)
    {
        var user = new UserDto
        {
            UserId = query.UserId,
            Email = $"api_user{query.UserId}@example.com"
        };


        return Task.FromResult(user);
    }
}