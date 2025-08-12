using Microsoft.Extensions.Caching.Memory;

namespace StateManagementExercise.Patterns;

public class MyMemoryStore : IMyStateStore
{
    private readonly IMemoryCache _memoryCache;

    public MyMemoryStore(IMemoryCache memoryCache)
    {
        _memoryCache = memoryCache;
    }

    public T Get<T>(HttpContext context, string key)
    {
        return _memoryCache.TryGetValue(key, out T value) ? value : default!;
    }

    public void Set<T>(HttpContext context, string key, T value)
    {
        _memoryCache.Set(key, value);
    }
}
