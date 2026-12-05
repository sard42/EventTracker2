using EventTrackerService.Services;

namespace EventTrackerService.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDocServices(this IServiceCollection services)
    {
        services.AddOpenApi();

        return services;
    }

    public static IServiceCollection AddAppServices(this IServiceCollection services)
    {
        services.AddScoped<IEventService, EventService>();

        return services;
    }
}
