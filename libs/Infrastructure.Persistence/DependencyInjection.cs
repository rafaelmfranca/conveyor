using Application.Abstractions;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
        => services
            // TODO: Create DatabaseOptions
            .AddDbContext<ConveyorDbContext>(o => o.UseNpgsql(configuration.GetConnectionString("Database")))
            .AddScoped<IJobRepository, JobRepository>();

    public static async Task InitializeDatabaseAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ConveyorDbContext>();
        await dbContext.Database.MigrateAsync();
    }
}