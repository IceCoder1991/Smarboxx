using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Smartboxx.Api.SmokeTests;

public sealed class ApiSmokeTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ApiSmokeTests(WebApplicationFactory<Program> factory) => _client = factory.CreateClient();

    [Fact]
    public async Task Health_endpoint_is_available()
    {
        var response = await _client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Host_composes_all_six_modules()
    {
        var modules = await _client.GetFromJsonAsync<string[]>("/api/modules");
        Assert.Equal(6, modules?.Length);
    }
}
