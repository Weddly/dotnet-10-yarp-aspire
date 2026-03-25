var builder = DistributedApplication.CreateBuilder(args);

// Register APIs
var products = builder.AddProject<Projects.products_api>("products");
var stocks = builder.AddProject<Projects.stocks_api>("stocks");
var users = builder.AddProject<Projects.users_api>("users");

// Register YARP
var gateway = builder.AddProject<Projects.yarp_gateway>("gateway")
    .WithReference(products)
    .WithReference(stocks)
    .WithReference(users);

builder.Build().Run();
