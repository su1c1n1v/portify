using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace PortifyAPI.Features.Shared.Cache;

public interface ICache
{
    Task<T?> Get<T>(string key) where T : class;
    Task Set<T>(string key, T value, TimeSpan? absoluteExpirationRelativeToNow = null) where T : class;
}

public class MemoryCache(IMemoryCache cache, ILogger<MemoryCache> logger, IOptions<CacheSettings> cacheSettings) : ICache
{
    public Task<T?> Get<T>(string key) where T : class
    {
        if (cache.TryGetValue(key, out T? value))
        {
            logger.LogDebug("Cache hit for key: {Key}", key);
            return Task.FromResult(value);
        }

        logger.LogDebug("Cache miss for key: {Key}", key);
        return Task.FromResult<T?>(null);
    }

    public Task Set<T>(string key, T value, TimeSpan? absoluteExpirationRelativeToNow = null) where T : class
    {
        var options = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = absoluteExpirationRelativeToNow ?? TimeSpan.FromMinutes(cacheSettings.Value.DefaultExpirationMinutes)
        };

        cache.Set(key, value, options);
        logger.LogDebug("Value cached for key: {Key} with expiration: {Expiration}", key, options.AbsoluteExpirationRelativeToNow);
        return Task.CompletedTask;
    }
}
