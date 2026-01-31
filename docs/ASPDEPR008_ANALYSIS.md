# ASPDEPR008 Deprecated API Analysis

This document identifies all instances of deprecated APIs that will cause build errors when migrating to .NET 10. These must be refactored **before** Phase 2 (updating target frameworks to `net10.0`) can proceed.

---

## Summary

| Category | Count | Severity |
|----------|-------|----------|
| `WebHost.CreateDefaultBuilder` usage | 2 | **High** |
| `new TestServer(IWebHostBuilder)` usage | 80+ | **High** |
| `IWebHostBuilder` return types | 2 | **High** |

**Total estimated refactoring:** 80+ locations across 15 files

---

## What is ASPDEPR008?

In .NET 10, Microsoft has deprecated the following APIs with error-level severity:

| Deprecated API | Replacement |
|----------------|-------------|
| `WebHost.CreateDefaultBuilder()` | `WebApplication.CreateBuilder()` or `Host.CreateDefaultBuilder()` |
| `IWebHostBuilder` | `WebApplicationBuilder` |
| `new TestServer(IWebHostBuilder)` | `new TestServer(IServiceProvider)` or `WebApplicationFactory<T>` |

See: https://aka.ms/aspnet/deprecate/008

---

## Affected Files

### 1. Production Code

#### `src/Service/Program.cs`

| Line | Issue | Code |
|------|-------|------|
| 304 | Returns `IWebHostBuilder` | `public static IWebHostBuilder CreateWebHostBuilder(string[] args)` |
| 305-312 | Uses `WebHost.CreateDefaultBuilder()` | Creates deprecated WebHost |
| 316 | Returns `IWebHostBuilder` | `public static IWebHostBuilder CreateWebHostFromInMemoryUpdatableConfBuilder(string[] args)` |
| 317 | Uses `WebHost.CreateDefaultBuilder()` | Creates deprecated WebHost |

**Required refactoring:** 
- Replace these helper methods with `WebApplication.CreateBuilder()` pattern
- Update all callers to use new pattern

---

### 2. Test Code - Authentication Tests

#### `src/Service.Tests/Authentication/JwtTokenAuthenticationUnitTests.cs`
- Lines 316, 382: Uses TestServer with IWebHostBuilder

#### `src/Service.Tests/Authentication/SimulatorAuthenticationUnitTests.cs`
- Line 68: Uses TestServer with IWebHostBuilder

#### `src/Service.Tests/Authentication/EasyAuthAuthenticationUnitTests.cs`
- Line 405: Uses TestServer with IWebHostBuilder

#### `src/Service.Tests/Authentication/Helpers/WebHostBuilderHelper.cs`
- Lines 67, 152, 222: Uses TestServer and IWebHostBuilder patterns
- **This file is a shared helper** - refactoring this may help multiple test files

---

### 3. Test Code - Configuration Tests

#### `src/Service.Tests/Configuration/ConfigurationTests.cs`

This is the **largest affected file** with 50+ instances:

| Line Range | Pattern |
|------------|---------|
| 699, 703 | `new TestServer(Program.CreateWebHostFromInMemoryUpdatableConfBuilder(args))` |
| 732 | `Program.CreateWebHostBuilder(args).Build()` |
| 980, 999, 1016, 1031, 1046, 1068, 1107, 1186, 1218, 1228, 1246, 1266, 1286, 1308, 1322, 1432, 1449 | `new TestServer(...)` |
| 1957, 2095, 2189, 2239, 2297, 2374, 2462, 2519, 2593, 2627, 2707, 2828, 2946, 3028, 3163, 3271, 3365, 3440, 3493, 3665, 3704, 3711, 3780, 3849, 4037, 4576, 4638, 4698, 4794, 4915, 5013, 5112, 5195 | `new TestServer(...)` |

#### `src/Service.Tests/Configuration/CorsUnitTests.cs`
- Lines 75, 96, 126, 151: Uses TestServer

#### `src/Service.Tests/Configuration/CorrelationIdTests.cs`
- Lines 34, 53, 74, 98: Uses TestServer

#### `src/Service.Tests/Configuration/HealthEndpointTests.cs`
- Lines 93, 620: Uses TestServer with CreateWebHostBuilder

#### `src/Service.Tests/Configuration/HealthEndpointRolesTests.cs`
- Line 73: Uses TestServer with CreateWebHostBuilder

#### `src/Service.Tests/Configuration/LoadConfigViaEndpoint.cs`
- Lines 27, 49: Uses TestServer with CreateWebHostFromInMemoryUpdatableConfBuilder

---

### 4. Test Code - Cosmos Tests

#### `src/Service.Tests/CosmosTests/QueryTests.cs`
- Lines 493, 561: Uses TestServer with CreateWebHostBuilder

#### `src/Service.Tests/CosmosTests/MutationTests.cs`
- Lines 601, 731: Uses TestServer with CreateWebHostBuilder

#### `src/Service.Tests/CosmosTests/TestBase.cs`
- Line 168: Uses `WithWebHostBuilder`

---

### 5. Test Code - SQL Tests

#### `src/Service.Tests/SqlTests/SqlTestBase.cs`
- Line 175: Uses `WithWebHostBuilder`

#### `src/Service.Tests/SqlTests/GraphQLQueryTests/GraphQLQueryTestBase.cs`
- Line 2341: Uses TestServer with CreateWebHostBuilder

---

### 6. Test Code - OpenAPI Tests

#### `src/Service.Tests/OpenApiDocumentor/OpenApiTestBootstrap.cs`
- Line 56: Uses TestServer with CreateWebHostBuilder

---

## Refactoring Strategy

### Option A: Update to WebApplicationFactory (Recommended)

Replace `TestServer` + `IWebHostBuilder` pattern with `WebApplicationFactory<TProgram>`:

**Before (.NET 8):**
```csharp
using TestServer server = new(Program.CreateWebHostBuilder(args));
var client = server.CreateClient();
```

**After (.NET 10):**
```csharp
var factory = new WebApplicationFactory<Program>()
    .WithWebHostBuilder(builder =>
    {
        builder.ConfigureServices(services => { /* ... */ });
    });
var client = factory.CreateClient();
```

### Option B: Update Program.cs to use WebApplicationBuilder

Replace the deprecated helper methods:

**Before (.NET 8):**
```csharp
public static IWebHostBuilder CreateWebHostBuilder(string[] args) =>
    WebHost.CreateDefaultBuilder(args)
        .ConfigureAppConfiguration((_, builder) => { /* ... */ })
        .UseStartup<Startup>();
```

**After (.NET 10):**
```csharp
public static WebApplication CreateWebApplication(string[] args)
{
    var builder = WebApplication.CreateBuilder(args);
    // Configuration
    var app = builder.Build();
    // Middleware
    return app;
}
```

---

## Implementation Order

1. **First:** Refactor `src/Service/Program.cs`
   - Create new `WebApplicationBuilder`-based methods
   - Keep old methods temporarily for backward compatibility
   
2. **Second:** Create test infrastructure helpers
   - Update `WebHostBuilderHelper.cs` to use `WebApplicationFactory`
   - Create shared test factory base class

3. **Third:** Update test files (by priority)
   - `ConfigurationTests.cs` (largest impact - 50+ changes)
   - `CorsUnitTests.cs`, `CorrelationIdTests.cs` (smaller, good for pattern validation)
   - Authentication tests
   - Cosmos and SQL tests

4. **Fourth:** Remove deprecated methods from `Program.cs`

---

## Estimated Effort

| Task | Estimate |
|------|----------|
| Refactor Program.cs | 2-4 hours |
| Create test infrastructure | 2-4 hours |
| Update ConfigurationTests.cs | 4-8 hours |
| Update other test files | 4-6 hours |
| Testing and validation | 2-4 hours |

**Total: 14-26 hours of development work**

---

## Risks

| Risk | Mitigation |
|------|------------|
| Tests may behave differently with new infrastructure | Run full test suite after each batch of changes |
| Missing service registrations in new pattern | Compare DI container registrations before/after |
| Breaking changes in test assumptions | Review each test for IWebHost-specific behavior |

---

## References

- [ASP.NET Core Deprecation Warnings](https://learn.microsoft.com/aspnet/core/fundamentals/servers/deprecate)
- [WebApplicationFactory for Integration Testing](https://learn.microsoft.com/aspnet/core/test/integration-tests)
- [Migration from WebHost to Host](https://learn.microsoft.com/aspnet/core/migration/22-to-30)
