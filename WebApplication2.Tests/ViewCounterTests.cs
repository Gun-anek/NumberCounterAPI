using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace WebApplication2.Tests;

[CollectionDefinition("SequentialCounter", DisableParallelization = true)]
public sealed class SequentialCounterCollection { }

[Collection("SequentialCounter")]
public sealed class ViewCounterTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ViewCounterTests(TestWebApplicationFactory factory)
    {
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            BaseAddress = new Uri("http://localhost"),
        });
    }

    [Fact]
    public async Task DeleteToZero()
    {
        await _client.PostAsync("/api/view/counter", null);
        await _client.DeleteAsync("/api/view/counter");

        var value = await _client.GetFromJsonAsync<int>("/api/view/counter");
        Assert.Equal(0, value);
    }

    [Fact]
    public async Task IncreaseNumber()
    {
        await _client.DeleteAsync("/api/view/counter");

        var a = await _client.PostAsync("/api/view/counter", null);
        var b = await _client.PostAsync("/api/view/counter", null);
        Assert.Equal(HttpStatusCode.OK, a.StatusCode);
        Assert.Equal(HttpStatusCode.OK, b.StatusCode);
        Assert.Equal(1, await a.Content.ReadFromJsonAsync<int>());
        Assert.Equal(2, await b.Content.ReadFromJsonAsync<int>());
        Assert.Equal(2, await _client.GetFromJsonAsync<int>("/api/view/counter"));
    }

    [Fact]
    public async Task ParallelRequest()
    {
        await _client.DeleteAsync("/api/view/counter");

        const int parallelRequests = 500;
        var tasks = new Task<HttpResponseMessage>[parallelRequests];
        for (var i = 0; i < parallelRequests; i++)
            tasks[i] = _client.PostAsync("/api/view/counter", null);

        await Task.WhenAll(tasks);
        foreach (var t in tasks)
        {
            var response = await t;
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        var final = await _client.GetFromJsonAsync<int>("/api/view/counter");
        Assert.Equal(parallelRequests, final);
    }
}
