using System.Threading;
using System.Threading.Tasks;
using MinimalCQRS.Queries;
using MinimalCQRS.SampleConsole.Models;

namespace MinimalCQRS.SampleConsole.Queries;

public sealed class GetUserHandler : IQueryHandler<GetUserQuery, UserDto>
{
    public Task<UserDto> HandleAsync(GetUserQuery query, CancellationToken ct = default)
    {
        var user = new UserDto
        {
            UserId = query.UserId,
            Email = $"user{query.UserId}@example.com"
        };


        return Task.FromResult(user);
    }
}