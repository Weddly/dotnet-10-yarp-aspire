This is a project to explore the use o YARP based on AntonDevTips article.

# Steps of creation

### Install YARP

```
dotnet add package Yarp.ReverseProxy
```

#### Configuration of appsettings.json

- **Routes** define how incoming requests are matched and which cluster handles them
- **Match.Path** uses pattern matching - {\*\*catch-all} captures everything after /products/
- **Clusters** define groups of backend destinations
- **Destinations** specify the actual backend service addresses

When a client sends a request to http://localhost/products/123, YARP forwards it to http://localhost:5001/products/123.

#### Multiple API orchestration

- Requests to http://localhost/shipments/123 route to the Shipments Service
- Requests to http://localhost/stocks/456 route to the Stocks Service
- Requests to http://localhost/users/789 route to the Users Service

#### Basic orchestration with multiple terminals:

```
.\run-all.ps1
```

---

#### Modern orchestration with Aspire:

Install Aspire Templates

```
dotnet new install Aspire.ProjectTemplates
```

Create Aspire AppHost

```
dotnet new aspire-apphost -n AppHost
```

The Aspire AppHost is the orchestration project in a distributed application built with Microsoft Aspire. It is a code-first control plane where developers define their application's architecture, services, and their relationships using C# or TypeScript, instead of managing scattered configuration files

Add the projects to AppHost solution

```
dotnet add AppHost/AppHost.csproj reference products-api/products-api.csproj
dotnet add AppHost/AppHost.csproj reference stocks-api/stocks-api.csproj
dotnet add AppHost/AppHost.csproj reference users-api/users-api.csproj
dotnet add AppHost/AppHost.csproj reference yarp-gateway/yarp-gateway.csproj
```

Run the AppHost

```
dotnet run --project AppHost
```

Now you can access the Aspire Dashboard on the configured AppHost applicationUrl and manage the automaticaly running APIs and gateway.

---

### Load Balancing

When your application scales, you may need to run multiple instances of the same service to handle increased traffic. Load balancing spreads incoming requests across these service instances to ensure no single instance becomes overwhelmed.

YARP provides built-in load balancing strategies that automatically distribute traffic across multiple destinations within a cluster.

##### Load Balancing Strategies (YARP)

YARP supports several load balancing policies:

- _PowerOfTwoChoices_ (default) - picks two random destinations and chooses the one with fewer active requests
- _RoundRobin_ - spreads requests evenly across all destinations in sequence
- _Random_ - randomly selects a destination for each request
- _FirstAlphabetical_ - always picks the first destination alphabetically (useful for testing)
- _LeastRequests_ - routes to the destination with the fewest active requests

##### HealthChecks

For route traffic only to healthy instances. If an instance fails its health check, YARP automatically stops sending requests to it until it recovers.

```
dotnet add package Microsoft.Extensions.Diagnostics.HealthChecks
```

**Active Health Checks** periodically send requests to the /health endpoint of each destination:

- Interval - how often to check (every 10 seconds)
- Timeout - how long to wait for a response (5 seconds)
- Policy - when to mark a destination as unhealthy (after consecutive failures)
- Path - the health check endpoint on the backend service

**Passive Health Checks** monitor actual traffic and mark destinations as unhealthy based on real request failures:

- Policy - what triggers marking as unhealthy (transport failures like connection errors)
- ReactivationPeriod - how long to wait before trying an unhealthy destination again (1 minute)

---

### Centralized Authentication and Authorization

In a microservices architecture, handling authentication and authorization at the API Gateway level simplifies security management. Instead of implementing authentication in every backend service, you validate tokens once at the gateway and forward authenticated requests to backend services.

This approach provides several benefits:

- Backend services do not need to validate tokens themselves
- You can enforce consistent security policies across all services
- Token validation happens once, reducing overhead
- Backend services receive authenticated user information through headers

##### JWT Token Validation at Gateway Level

```
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
```

The `AuthorizationPolicy: "default"` setting requires authentication for these routes. Requests without a valid JWT token receive a 401 Unauthorized response.

Another option is `AuthorizationPolicy: anonymous`. This allows unauthenticated requests to these routes.

You can also configure custom Authorization policies at the gateway level (that we use for `stocks-cluster`).

---

### Backend-For-Frontend (BFF) Gateway

The Backend-For-Frontend pattern creates specialized API gateways for different client types. Mobile apps, web applications, and third-party integrations often need different data formats, aggregation levels, and performance characteristics.

Instead of forcing all clients to use the same API, you create tailored endpoints that serve each client's specific needs.

Why Use BFF Pattern:

- Mobile apps need smaller payloads and fewer round trips
- Web applications can handle larger responses and more complex data
- Different clients need different authentication mechanisms
- You can optimize responses for each platform without affecting others

---

### Request Routing, Path Rewriting and Versioning

Path rewriting allows you to transform incoming request URLs before forwarding them to backend services.
This is useful when:

- Your public API structure differs from your internal service structure
- You need to support multiple API versions
- You want to expose different endpoints to different clients (A/B testing)

YARP provides transformation capabilities that let you modify paths, query strings, and headers.

##### ASP.NET API Versioning (formerly Microsoft.AspNetCore.Mvc.Versioning)

```
dotnet add package Asp.Versioning.Http
```

---

### Traffic Shaping and Rate Limiting

Rate limiting protects your backend services from being overwhelmed by too many requests. Without rate limiting, a single client can consume all available resources, causing service degradation or outages for other users.

YARP does not include built-in rate limiting, but you can integrate ASP.NET Core's rate limiting middleware to control traffic at the gateway level.

ASP.NET Core 7.0 and later includes built-in rate limiting middleware.

---

### Observability and Centralized Logging

Observability is essential for understanding what happens inside your API Gateway. Without proper logging and tracing, debugging issues in a distributed system becomes pretty hard.

YARP integrates seamlessly with ASP.NET Core's logging infrastructure and OpenTelemetry for distributed tracing.

For structured logging, install Serilog:

```
dotnet add package Serilog.AspNetCore
dotnet add package Serilog.Sinks.Seq

```

OpenTelemetry provides distributed tracing, metrics, and logs. Install the required packages:

```
dotnet add package OpenTelemetry.Exporter.OpenTelemetryProtocol
dotnet add package OpenTelemetry.Extensions.Hosting
dotnet add package OpenTelemetry.Instrumentation.AspNetCore
dotnet add package OpenTelemetry.Instrumentation.Http
dotnet add package OpenTelemetry.Instrumentation.Runtime

```

---

[Source](https://antondevtips.com/blog/yarp-as-api-gateway-in-dotnet?utm_campaign=YARP+as+API+Gateway+in+.NET%3A+7+Real-World+Scenarios+You+Should+Know+-+20901572&utm_medium=email&utm_source=convertkit#centralized-authentication-and-authorization)
