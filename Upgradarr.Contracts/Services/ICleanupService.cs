namespace Upgradarr.Contracts.Services;

public interface ICleanupService
{
    Task<List<QueueRecordDto>?> GetTrackedDownloadsAsync(CancellationToken cancellationToken = default);

    Task RunCleanupAsync(CancellationToken cancellationToken = default);
}
