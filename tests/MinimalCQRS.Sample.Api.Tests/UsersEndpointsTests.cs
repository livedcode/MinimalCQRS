using System.Net;
using System.Net.Http.Json;

namespace MinimalCQRS.Sample.Api.Tests;

public sealed class UsersEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public UsersEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostUsers_WithoutBody_Returns400()
    {
        var response = await _client.PostAsync("/users", content: null);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.NotNull(payload);
        Assert.NotEmpty(payload!.Errors);
    }

    [Fact]
    public async Task PostUsers_InvalidEmail_Returns400_WithValidationErrors()
    {
        var response = await _client.PostAsJsonAsync("/users", new { email = "demo" });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.NotNull(payload);
        Assert.Contains(payload!.Errors, e => e.Contains("Email format is invalid", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task PostUsers_ValidEmail_Returns200_WithId()
    {
        var response = await _client.PostAsJsonAsync("/users", new { email = "demo@example.com" });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadFromJsonAsync<CreateUserResponse>();
        Assert.NotNull(json);
        Assert.True(json!.Id > 0);
    }

    private sealed class ErrorResponse
    {
        public string[] Errors { get; init; } = Array.Empty<string>();
    }

    private sealed class CreateUserResponse
    {
        public int Id { get; init; }
        public string Message { get; init; } = string.Empty;
    }
}
