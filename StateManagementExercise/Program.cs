using StateManagementExercise.Patterns;

var builder = WebApplication.CreateBuilder(args);

string stateType = builder.Configuration["StateType"] ?? "Memory";

switch (stateType)
{
    case "Distributed":
        builder.Services.AddMyDistributedStore();
        break;
    case "Cookie":
        builder.Services.AddMyCookieStore();
        break;
    case "Session":
        builder.Services.AddMySessionStore();
        break;
    default:
        builder.Services.AddMyMemoryStore();
        break;
}

var app = builder.Build();

if (stateType == "Session")
{
    app.UseSession();
}

app.MapGet("/counter", (HttpContext context, IMyStateStore store) =>
{
    string key = "MyCounter";
    int count = store.Get<int>(context, key);
    count++;
    store.Set(context, key, count);
    return $"Current Count ({stateType}): {count}";
});

app.Run();
