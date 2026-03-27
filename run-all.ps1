Write-Host "Starting all services with dotnet watch..."

$env:ASPNETCORE_ENVIRONMENT="Development"

Start-Process powershell -ArgumentList "dotnet watch --project .\products-api\products-api.csproj run --urls=http://localhost:5001"
Start-Process powershell -ArgumentList "dotnet run --project .\products-api\products-api.csproj run --urls=http://localhost:5011"
Start-Process powershell -ArgumentList "dotnet run --project .\products-api\products-api.csproj run --urls=http://localhost:5021"
Start-Process powershell -ArgumentList "dotnet watch --project .\stocks-api\stocks-api.csproj run --urls=http://localhost:5002"
Start-Process powershell -ArgumentList "dotnet watch --project .\users-api\users-api.csproj run --urls=http://localhost:5003"
Start-Process powershell -ArgumentList "dotnet run --project .\users-api\users-api.csproj run --urls=http://localhost:5013"
Start-Process powershell -ArgumentList "dotnet watch --project .\yarp-gateway\yarp-gateway.csproj run --urls=http://localhost:5000"