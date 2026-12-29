using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.FluentUI.AspNetCore.Components;
using Upgradarr.Client.Clients;
using Upgradarr.Contracts.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddHttpClient(Options.DefaultName).ConfigureHttpClient(client => client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress));

builder.Services.AddFluentUIComponents();

builder.Services.AddScoped<ICleanupService, CleanupService>();
builder.Services.AddScoped<IUpgradeService, UpgradeService>();

await builder.Build().RunAsync();
