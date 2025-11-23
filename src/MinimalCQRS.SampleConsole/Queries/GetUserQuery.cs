using MinimalCQRS.Queries;
using MinimalCQRS.Queries;
using MinimalCQRS.SampleConsole.Models;

namespace MinimalCQRS.SampleConsole.Queries;

public sealed class GetUserQuery : IQuery<UserDto>
{
    public int UserId { get; init; }
}
