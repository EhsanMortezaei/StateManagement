namespace StateManagementExercise.Patterns;

public static class StoreExtensions
{
    public static IServiceCollection AddMyMemoryStore(this IServiceCollection services)
    {
        services.AddMemoryCache();
        services.AddScoped<IMyStateStore, MyMemoryStore>();
        return services;
    }

    public static IServiceCollection AddMyDistributedStore(this IServiceCollection services)
    {
        services.AddDistributedMemoryCache();
        services.AddScoped<IMyStateStore, MyDistributedStore>();
        return services;
    }

    public static IServiceCollection AddMyCookieStore(this IServiceCollection services)
    {
        services.AddScoped<IMyStateStore, MyCookieStore>();
        return services;
    }

    public static IServiceCollection AddMySessionStore(this IServiceCollection services)
    {
        services.AddDistributedMemoryCache();

        services.AddSession(options =>
        {
            options.IdleTimeout = TimeSpan.FromMinutes(10);
            options.Cookie.IsEssential = true;
        });

        services.AddScoped<IMyStateStore, MySessionStore>();
        return services;
    }
}