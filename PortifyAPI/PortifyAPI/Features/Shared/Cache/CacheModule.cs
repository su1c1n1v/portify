using StackExchange.Redis;

namespace PortifyAPI.Features.Shared.Cache;

public static class CacheModule
{
    public static IServiceCollection RegisterCaches(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IConnectionMultiplexer>(sp =>
        {
            var redisConfiguration = configuration.GetConnectionString("Redis") ?? "localhost";
            return ConnectionMultiplexer.Connect(redisConfiguration);
        });

        services.AddScoped<ICache, RedisCache>();

        return services;
    }
}