namespace StateManagementExercise.Patterns;

public class MyCookieStore : IMyStateStore
{
    public T Get<T>(HttpContext context, string key)
    {
        if (context.Request.Cookies.TryGetValue(key, out var value))
        {
            return (T)Convert.ChangeType(value, typeof(T));
        }
        return default!;
    }

    public void Set<T>(HttpContext context, string key, T value)
    {
        context.Response.Cookies.Append(key, value!.ToString()!, new CookieOptions
        {
            Path = "/",
            Expires = DateTimeOffset.Now.AddMinutes(30)
        });
    }
}