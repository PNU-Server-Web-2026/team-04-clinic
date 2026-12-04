using System.Net;
using System.Net.Http.Json;

namespace ClinicAppointments.Api.Tests.Features.Health;

[Collection(ApiCollection.Name)]
public class HealthTests(ApiFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task GetHealth_ReturnsOkWithHealthyStatusAndNoChecks()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<HealthReportResponse>();
        Assert.NotNull(body);
        Assert.Equal("Healthy", body.Status);
        Assert.NotNull(body.Checks);
        Assert.Empty(body.Checks);
    }

    [Fact]
    public async Task GetHealthReady_ReturnsOkWithHealthyDatabaseCheck()
    {
        var response = await _client.GetAsync("/health/ready");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<HealthReportResponse>();
        Assert.NotNull(body);
        Assert.Equal("Healthy", body.Status);
        Assert.NotNull(body.Checks);

        var dbCheck = Assert.Single(body.Checks);
        Assert.Equal("AppDbContext", dbCheck.Key);
        Assert.Equal("Healthy", dbCheck.Value.Status);
    }

    private sealed record HealthReportResponse(
        string Status,
        IReadOnlyDictionary<string, HealthCheckEntryResponse> Checks);

    private sealed record HealthCheckEntryResponse(
        string Status,
        string? Description,
        double DurationMs);
}
