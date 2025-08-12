namespace StateManagementExercise.Patterns;

public interface IMyStateStore
{
    T Get<T>(HttpContext context, string key);
    void Set<T>(HttpContext context, string key, T value);
}
