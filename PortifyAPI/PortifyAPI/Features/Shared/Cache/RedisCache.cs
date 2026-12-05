using System.Text.Json;
using StackExchange.Redis;

namespace PortifyAPI.Features.Shared.Cache;

public class RedisCache(IConnectionMultiplexer redis) : ICache
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task Set<T>(string key, T value, TimeSpan? absoluteExpirationRelativeToNow = null) where T : class
    {
        var json = JsonSerializer.Serialize(value);
        var expiration = new Expiration(absoluteExpirationRelativeToNow ?? TimeSpan.FromMinutes(60));
        await _db.StringSetAsync(key, json, expiration);
    }

    public async Task<T?> Get<T>(string key) where T : class
    {
        var value = await _db.StringGetAsync(key);

        if (value.IsNullOrEmpty) return default;

        return JsonSerializer.Deserialize<T>(value!);
    }
}