using SerilogDemo.Application.Interfaces;
using SerilogDemo.Application.Services;
using SerilogDemo.Domain.Interfaces;
using SerilogDemo.Infrastructure.Logging;
using SerilogDemo.Infrastructure.Persistence;

namespace SerilogDemo.API.Extensions;

/// <summary>
/// Extension methods for clean dependency injection registration.
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAppLogger(this IServiceCollection services, IWebHostEnvironment environment)
    {
        var logPath = Path.Combine(
            environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"),
            "Logs");

        Directory.CreateDirectory(logPath);
        // Use Async version
        services.AddSingleton<IAppLogger>(provider => new AppLoggerAsync(logPath));

        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        return services;
    }

    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<IProductRepository, InMemoryProductRepository>();
        return services;
    }
}