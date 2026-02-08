using Application;
using Infrastructure.MessageBus;
using Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Worker.Consumers;

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = Path.GetDirectoryName(typeof(Program).Assembly.Location)
});

builder.Configuration
    .SetBasePath(builder.Environment.ContentRootPath)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

builder.Services
    .AddApplication()
    .AddPersistence(builder.Configuration)
    .AddMessageBus(builder.Configuration, bus => { bus.AddConsumer<JobQueuedConsumer>(); });

var host = builder.Build();
await host.Services.InitializeDatabaseAsync();
await host.RunAsync();