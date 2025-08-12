namespace StateManagementExercise.Patterns;

public class MySessionStore : IMyStateStore
{
    public T Get<T>(HttpContext context, string key)
    {
        if (typeof(T) == typeof(int))
        {
            var val = context.Session.GetInt32(key) ?? 0;
            return (T)(object)val;
        }
        var str = context.Session.GetString(key);
        return str == null ? default! : (T)Convert.ChangeType(str, typeof(T));
    }

    public void Set<T>(HttpContext context, string key, T value)
    {
        if (value is int intValue)
            context.Session.SetInt32(key, intValue);
        else
            context.Session.SetString(key, value!.ToString()!);
    }
}