using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Upgradarr.Contracts.Services;

namespace Upgradarr.Api.Endpoints;

public static class UpgradeEndpoints
{
    extension(IEndpointRouteBuilder routes)
    {
        public void MapUpgradeEndpoints()
        {
            var upgradeApi = routes.MapGroup("/upgrade");

            upgradeApi
                .MapGet("/", async (IUpgradeService service, CancellationToken cancellationToken) => await service.GetUpgradeStatesAsync(cancellationToken))
                .WithName("GetUpgradeStates");

            upgradeApi
                .MapGet("/pending", async (IUpgradeService service, CancellationToken cancellationToken) =>
                    await service.GetPendingUpgradeStatesAsync(cancellationToken)
                )
                .WithName("GetPendingUpgradeStates");

            upgradeApi
                .MapPost("/requeue", async (IUpgradeService service, CancellationToken cancellationToken) =>
                {
                    await service.RequeueAllUpgradeStatesAsync(cancellationToken);
                    return Results.NoContent();
                })
                .WithName("RequeueAllUpgradeStates");
        }
    }
}
