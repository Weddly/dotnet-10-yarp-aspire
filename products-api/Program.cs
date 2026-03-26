var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/products/{id:int}", (int id) =>
{
    return Results.Ok(new { Id = id, Name = "Test Product", Instance = Environment.ProcessId });
});

app.MapGet("/health", () => Results.Ok(new { status = "Healthy", Instance = Environment.ProcessId }));

app.Run();
