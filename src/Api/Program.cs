var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapHealthChecks("/health");
app.MapGet("/hello/{name}", (string name) => new Greeting($"Hello, {name}!"));

app.Run();

public record Greeting(string Message);
