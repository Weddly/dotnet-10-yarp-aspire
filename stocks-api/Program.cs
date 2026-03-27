using Asp.Versioning;
using Asp.Versioning.Conventions;

var builder = WebApplication.CreateBuilder(args);

// Configure versioning
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;

    // Choose how version is read
    options.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),     // /v1/
        new QueryStringApiVersionReader("v"), // ?v=1
        new HeaderApiVersionReader("x-api-version")
    );
});

var app = builder.Build();

var versionSet = app.NewApiVersionSet()
    .HasApiVersion(1.0)
    .HasApiVersion(2.0)
    .ReportApiVersions()
    .Build();

var group = app.MapGroup("/stocks/v{version:apiVersion}")
               .WithApiVersionSet(versionSet);

group.MapGet("/{id:int}", (int id) =>
{
    return Results.Ok(new { Id = id, Name = "Test Stock V1" });
})
.MapToApiVersion(1.0);

group.MapGet("/{id:int}", (int id) =>
{
    return Results.Ok(new { Id = id, Name = "Test Stock V2", Extra = "More data" });
})
.MapToApiVersion(2.0);


app.Run();
