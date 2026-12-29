using Upgradarr.Contracts;
using Upgradarr.Contracts.Services;

namespace Upgradarr.Client.Clients;

public class CleanupService(HttpClient client) : ICleanupService
{
    public async Task<List<QueueRecordDto>?> GetTrackedDownloadsAsync(CancellationToken cancellationToken = default) =>
        await client.GetFromJsonAsync<List<QueueRecordDto>>("api/cleanup", cancellationToken: cancellationToken);

    public async Task RunCleanupAsync(CancellationToken cancellationToken = default)
    {
        var response = await client.PostAsync("api/cleanup/run", null, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
