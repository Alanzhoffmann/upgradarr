using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TUnit.AspNetCore;
using Upgradarr.Contracts;
using Upgradarr.Contracts.Services;
using Upgradarr.Data.Interfaces;
using Upgradarr.Domain.Interfaces;

namespace Upgradarr;

internal sealed class NoOpCleanupService : ICleanupService
{
    public async Task<List<QueueRecordDto>?> GetTrackedDownloadsAsync(CancellationToken cancellationToken = default) => [];

    public Task RunCleanupAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
}

internal sealed class NoOpUpgradeService : IInternalUpgradeService
{
    public Task AddItemsToFrontOfQueueAsync(IList<Upgradarr.Domain.ValueObjects.ItemToQueue> items, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public Task<bool> ProcessItemUpgradeAsync(Upgradarr.Domain.Entities.UpgradeState? state, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(false);
    }

    public Task ProcessUpgradeAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
}

public class MyTestFactory : TestWebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var dbId = Guid.NewGuid().ToString("N");
        builder.ConfigureAppConfiguration(
            (context, config) =>
            {
                config.AddInMemoryCollection(
                    new Dictionary<string, string?> { ["Data:ConnectionString"] = $"Data Source=file:{dbId}?mode=memory&cache=shared" }
                );
            }
        );

        builder.ConfigureServices(services =>
        {
            // Replace ICleanupService with a no-op so tests don't try to reach Sonarr/Radarr
            var existing = services.SingleOrDefault(d => d.ServiceType == typeof(ICleanupService));
            if (existing is not null)
                services.Remove(existing);
            services.AddScoped<ICleanupService, NoOpCleanupService>();

            // Replace IUpgradeService with a no-op so endpoint tests stay isolated
            var existingUpgrade = services.SingleOrDefault(d => d.ServiceType == typeof(IInternalUpgradeService));
            if (existingUpgrade is not null)
                services.Remove(existingUpgrade);
            services.AddScoped<IInternalUpgradeService, NoOpUpgradeService>();
        });

        base.ConfigureWebHost(builder);
    }
}

public class EndpointTests : WebApplicationTest<MyTestFactory, Program>
{
    [Before(Test)]
    public async Task WaitForMigrations()
    {
        var migrationState = Factory.Server.Services.GetRequiredService<IMigrationState>();
        while (!migrationState.IsDone)
        {
            await Task.Delay(100);
        }
    }

    [Test]
    public async Task GetUpgrades_ReturnsSuccess()
    {
        var client = Factory.CreateClient();
        var response = await client.GetAsync("/api/upgrade");
        response.EnsureSuccessStatusCode();

        var upgrades = await response.Content.ReadFromJsonAsync<List<UpgradeStateDto>>();
        await Assert.That(upgrades).IsNotNull();
    }

    [Test]
    public async Task GetCleanups_ReturnsSuccess()
    {
        var client = Factory.CreateClient();
        var response = await client.GetAsync("api/cleanup");
        response.EnsureSuccessStatusCode();

        var cleanups = await response.Content.ReadFromJsonAsync<List<QueueRecordDto>>();
        await Assert.That(cleanups).IsNotNull();
    }

    [Test]
    public async Task GetPendingUpgrades_ReturnsSuccess()
    {
        var client = Factory.CreateClient();
        var response = await client.GetAsync("api/upgrade/pending");
        response.EnsureSuccessStatusCode();

        var upgrades = await response.Content.ReadFromJsonAsync<List<UpgradeStateDto>>();
        await Assert.That(upgrades).IsNotNull();
    }

    [Test]
    public async Task RunCleanup_ReturnsSuccess()
    {
        var client = Factory.CreateClient();
        var response = await client.PostAsync("api/cleanup/run", null);
        response.EnsureSuccessStatusCode();
    }

    [Test]
    public async Task RequeueAllUpgrades_ReturnsSuccess()
    {
        var client = Factory.CreateClient();
        var response = await client.PostAsync("api/upgrade/requeue", null);
        response.EnsureSuccessStatusCode();
    }
}
