using Microsoft.AspNetCore.Mvc.Testing;

namespace ClinicAppointments.Api.Tests;

[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class ApiCollection : ICollectionFixture<ApiFactory>
{
    public const string Name = "API integration tests";
}

public abstract class ApiTestBase(ApiFactory factory) : IAsyncLifetime
{
    private WebApplicationFactory<Program>? _testHost;

    protected ApiFactory Factory { get; } = factory;
    protected HttpClient _client = null!;

    public async Task InitializeAsync()
    {
        await Factory.ResetDatabaseAsync();
        _testHost = Factory.WithWebHostBuilder(_ => { });
        _client = _testHost.CreateClient();
    }

    public async Task DisposeAsync()
    {
        _client.Dispose();
        if (_testHost is not null)
        {
            await _testHost.DisposeAsync();
        }
    }
}