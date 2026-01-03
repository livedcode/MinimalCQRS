using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Hosting;



namespace MinimalCQRS.Sample.Api.Tests;
public sealed class CustomWebApplicationFactory
    : WebApplicationFactory<Program>
{
    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        return base.CreateHost(builder);
    }
}