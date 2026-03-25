var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/users/{id:int}", (int id) =>
{
    return Results.Ok(new { Id = id, Name = "Test User" });
});

app.Run();
