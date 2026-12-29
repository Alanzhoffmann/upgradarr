using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Upgradarr.Contracts.Services;

namespace Upgradarr.Api.Endpoints;

public static class CleanupEndpoints
{
    extension(IEndpointRouteBuilder routes)
    {
        public void MapCleanupEndpoints()
        {
            var cleanupApi = routes.MapGroup("/cleanup");

            cleanupApi
                .MapGet("/", async (ICleanupService cleanupService, CancellationToken cancellationToken) =>
                    await cleanupService.GetTrackedDownloadsAsync(cancellationToken)
                )
                .WithName("GetTrackedDownloads");

            cleanupApi
                .MapPost("/run", async (ICleanupService cleanupService, CancellationToken cancellationToken) =>
                {
                    await cleanupService.RunCleanupAsync(cancellationToken);
                    return Results.Ok();
                })
                .WithName("RunCleanup");
        }
    }
}
