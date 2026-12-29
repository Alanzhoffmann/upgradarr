namespace Upgradarr.Contracts.Services;

public interface IUpgradeService
{
    Task<List<UpgradeStateDto>?> GetUpgradeStatesAsync(CancellationToken cancellationToken = default);

    Task<List<UpgradeStateDto>?> GetPendingUpgradeStatesAsync(CancellationToken cancellationToken = default);

    Task RequeueAllUpgradeStatesAsync(CancellationToken cancellationToken = default);
}
