using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace StateManagementExercise.Patterns;

public class MyDistributedStore : IMyStateStore
{
    private readonly IDistributedCache _distributedCache;

    public MyDistributedStore(IDistributedCache distributedCache)
    {
        _distributedCache = distributedCache;
    }

    public T Get<T>(HttpContext context, string key)
    {
        var str = _distributedCache.GetString(key);
        return str == null ? default! : JsonSerializer.Deserialize<T>(str);
    }

    public void Set<T>(HttpContext context, string key, T value)
    {
        var json = JsonSerializer.Serialize(value);
        _distributedCache.SetString(key, json);
    }
}