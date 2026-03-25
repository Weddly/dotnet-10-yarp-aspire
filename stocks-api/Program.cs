var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/stocks/{id:int}", (int id) =>
{
    return Results.Ok(new { Id = id, Name = "Test Stock" });
});

app.Run();
