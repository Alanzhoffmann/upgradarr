using Upgradarr.Contracts;
using Upgradarr.Contracts.Services;

namespace Upgradarr.Client.Clients;

public class UpgradeService(HttpClient client) : IUpgradeService
{
    public async Task<List<UpgradeStateDto>?> GetPendingUpgradeStatesAsync(CancellationToken cancellationToken = default) =>
        await client.GetFromJsonAsync<List<UpgradeStateDto>>("api/upgrade/pending", cancellationToken: cancellationToken);

    public async Task<List<UpgradeStateDto>?> GetUpgradeStatesAsync(CancellationToken cancellationToken = default) =>
        await client.GetFromJsonAsync<List<UpgradeStateDto>>("api/upgrade", cancellationToken: cancellationToken);

    public async Task RequeueAllUpgradeStatesAsync(CancellationToken cancellationToken = default)
    {
        var response = await client.PostAsync("api/upgrade/requeue", null, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
