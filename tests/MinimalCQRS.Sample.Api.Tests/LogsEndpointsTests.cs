using System.Net;
using System.Net.Http.Json;

namespace MinimalCQRS.Sample.Api.Tests;

public sealed class LogsEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public LogsEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostLogs_ValidBody_Returns200()
    {
        var response = await _client.PostAsJsonAsync("/logs", new { message = "hello" });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task PostLogs_InvalidBody_Returns400()
    {
        var response = await _client.PostAsJsonAsync("/logs", new { message = "" });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.NotNull(payload);
        Assert.NotEmpty(payload!.Errors);
    }

    private sealed class ErrorResponse
    {
        public string[] Errors { get; init; } = Array.Empty<string>();
    }
}
