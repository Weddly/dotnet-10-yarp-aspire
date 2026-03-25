This is a project to explore the use o YARP as a Proxy in .NET 10.

# Steps of creation

```
dotnet add package Yarp.ReverseProxy
```

### Configuration of appsettings.json

- **Routes** define how incoming requests are matched and which cluster handles them
- **Match.Path** uses pattern matching - {\*\*catch-all} captures everything after /products/
- **Clusters** define groups of backend destinations
- **Destinations** specify the actual backend service addresses

When a client sends a request to http://127.0.0.1:5000/products/123, YARP forwards it to http://localhost:5001/products/123.
