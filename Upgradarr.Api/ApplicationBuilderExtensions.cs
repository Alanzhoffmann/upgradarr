using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Upgradarr.Api.Endpoints;
using Upgradarr.Api.Middleware;
using Upgradarr.Application.BackgroundServices;
using Upgradarr.Application.Extensions;

namespace Upgradarr.Api;

public static class ApplicationBuilderExtensions
{
    public static void AddApiServices(this IHostApplicationBuilder builder)
    {
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        builder.Services.AddHostedService<UpgradeBackgroundService>();
        builder.Services.AddHostedService<CleanupBackgroundService>();

        builder.Services.AddApplicationServices();
    }

    public static void UseApiServices(this IApplicationBuilder app)
    {
        app.UseMiddleware<MigrationMiddleware>();
    }

    public static void MapApiEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapOpenApi();

        var apiGroup = endpoints.MapGroup("/api");
        apiGroup.MapCleanupEndpoints();
        apiGroup.MapUpgradeEndpoints();
    }
}
