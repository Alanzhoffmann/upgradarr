using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Upgradarr.Application.Options;
using Upgradarr.Application.Services;
using Upgradarr.Contracts.Services;
using Upgradarr.Data.Extensions;
using Upgradarr.Domain.Interfaces;
using Upgradarr.Integrations.Lidarr.Extensions;
using Upgradarr.Integrations.Radarr.Extensions;
using Upgradarr.Integrations.Sonarr.Extensions;

namespace Upgradarr.Application.Extensions;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddApplicationServices()
        {
            services.TryAddSingleton(TimeProvider.System);

            services.AddScoped<ICleanupService, CleanupService>();
            services.AddScoped<IUpgradeService, UpgradeService>();
            services.AddScoped<IInternalUpgradeService, UpgradeService>();

            services.AddOptions<CleanupOptions>().BindConfiguration(CleanupOptions.SectionName);

            services.AddData();

            services.AddRadarr();
            services.AddSonarr();
            services.AddLidarr();

            return services;
        }
    }
}
