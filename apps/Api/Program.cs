using Api.Extensions;
using Api.Workers;
using Application;
using Infrastructure.MessageBus;
using Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddPersistence(builder.Configuration)
    .AddMessageBus(builder.Configuration)
    .AddHostedService<PendingJobPublisherWorker>();

builder.Services
    .AddOpenApi()
    .AddHealthChecks();

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseHttpsRedirection();
app.MapApiEndpoints();
app.MapHealthChecks("/health");

await app.Services.InitializeDatabaseAsync();

app.Run();