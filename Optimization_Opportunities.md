# Data API Builder - Optimization Opportunities

This document outlines potential optimization opportunities identified in the Data API Builder codebase.

## 1. Query Building & SQL Generation

**Issue**: Extensive string concatenation in query builders

- **Location**: `BaseSqlQueryBuilder.cs`, `MsSqlQueryBuilder.cs`, `PostgresQueryBuilder.cs`, `MySqlQueryBuilder.cs`
- **Problem**: Multiple string concatenations using `+` operator and `string.Join()` with LINQ `Select()` calls
- **Impact**: High memory allocation and GC pressure during query generation
- **Recommendation**: 
  - Use `StringBuilder` consistently throughout query building
  - Cache frequently-used query patterns
  - Consider using `Span<char>` or `ArrayPool<char>` for temporary string operations

**Example**:
```csharp
// Current implementation in BaseSqlQueryBuilder.cs
protected string Build(List<Predicate> predicates, string separator = " AND ", bool isMultipleCreateOperation = false)
{
    if (isMultipleCreateOperation)
    {
        return "(" + string.Join(separator, predicates.Select(p => Build(p))) + ")";
    }
    return string.Join(separator, predicates.Select(p => Build(p)));
}
```

## 2. Caching Strategy

**Issue**: Cache key generation uses string concatenation

- **Location**: `CosmosQueryEngine.cs`, `SqlQueryEngine.cs`
- **Problem**: StringBuilder used for simple concatenations
- **Recommendation**: Use interpolated strings or pre-computed hash codes for cache keys

**Example**:
```csharp
// Current implementation in CosmosQueryEngine.cs
StringBuilder dataSourceKey = new(dataSourceName);
dataSourceKey.Append(":");
dataSourceKey.Append(structure.Continuation);
```

## 3. LINQ Performance

**Issue**: Multiple enumeration and materialization of collections

- **Location**: Throughout query builders and mutation builders
- **Problem**: Chains of `.Where().Select().ToArray()` causing multiple iterations
- **Recommendation**:
  - Use `for`/`foreach` loops for hot paths
  - Materialize collections once and reuse
  - Consider using `Span<T>` for stack-allocated collections

## 4. JSON Serialization/Deserialization

**Issue**: Repeated JSON parsing without pooling

- **Location**: `QueryExecutor.cs`, `SqlQueryEngine.cs`, `CosmosQueryEngine.cs`
- **Problem**: Creating new `JsonDocument` instances frequently
- **Recommendation**:
  - Reuse `JsonSerializerOptions` instances (already using `ArrayPoolWriter` which is good)
  - Consider using `Utf8JsonReader` directly for read-only scenarios
  - Pool `JsonDocument` instances where possible

## 5. Database Connection Management

**Issue**: Access token retrieval on every connection

- **Location**: `MsSqlQueryExecutor.cs`, `PostgreSqlQueryExecutor.cs`, `MySqlQueryExecutor.cs`
- **Problem**: Token validation happens on each connection creation
- **Recommendation**:
  - Implement connection pooling with token refresh
  - Cache valid tokens more aggressively
  - Use background token refresh before expiration

**Example**:
```csharp
// Current implementation in MsSqlQueryExecutor.cs
string? accessToken = accessTokenFromController ??
    (IsDefaultAccessTokenValid() ?
        ((AccessToken)_defaultAccessToken!).Token :
        await GetAccessTokenAsync());
```

## 6. Dependency Injection Lifetimes

**Issue**: Potential over-use of Singleton services

- **Location**: `Startup.cs`
- **Problem**: Many services registered as Singleton that could be Scoped
- **Recommendation**:
  - Review service lifetimes - use Scoped for request-specific services
  - Consider using `ObjectPool<T>` for frequently created objects
  - Reduce singleton logger factory creations

**Example**:
```csharp
// Current implementation in Startup.cs
services.AddSingleton<ILogger<ISqlMetadataProvider>>(implementationFactory: (serviceProvider) =>
{
    LogLevelInitializer logLevelInit = new(MinimumLogLevel, typeof(ISqlMetadataProvider).FullName, _configProvider, _hotReloadEventHandler);
    ILoggerFactory? loggerFactory = CreateLoggerFactoryForHostedAndNonHostedScenario(serviceProvider, logLevelInit);
    return loggerFactory.CreateLogger<ISqlMetadataProvider>();
});
```

## 7. Async/Await Patterns

**Issue**: Synchronous operations in async methods

- **Location**: `QueryExecutor.cs`
- **Problem**: Mix of sync and async database operations
- **Recommendation**:
  - Use `ConfigureAwait(false)` consistently for library code
  - Avoid sync-over-async patterns
  - Use `ValueTask<T>` for frequently-called methods that often complete synchronously

## 8. GraphQL Schema Building

**Issue**: Schema rebuilt on every configuration change

- **Location**: `QueryBuilder.cs`, `MutationBuilder.cs`
- **Problem**: Expensive schema generation without incremental updates
- **Recommendation**:
  - Implement incremental schema updates
  - Cache schema fragments
  - Use lazy initialization for rarely-used schema parts

## 9. Collection Allocations

**Issue**: Frequent `List<T>` and `Dictionary<T>` allocations

- **Location**: Throughout query structures and builders
- **Problem**: Many small collections created and discarded
- **Recommendation**:
  - Use `ArrayPool<T>` for temporary arrays
  - Reuse collection instances via object pooling
  - Consider `ValueList<T>` or `PooledList<T>` for small collections

## 10. String Operations

**Issue**: Repeated string operations without caching

- **Location**: `BaseSqlQueryBuilder.cs`, identifier quoting
- **Problem**: `QuoteIdentifier()` called repeatedly on same identifiers
- **Recommendation**:
  - Cache quoted identifiers
  - Use `ReadOnlySpan<char>` for string parsing
  - Implement string interning for frequently-used identifiers

## 11. Parallel Processing

**Issue**: Sequential processing where parallelism could help

- **Location**: Health checks use parallelism (good!), but query execution doesn't
- **Recommendation**:
  - Consider parallel query execution for independent subqueries
  - Use `Parallel.ForEachAsync` for batch operations
  - Implement query batching for multiple independent requests

**Example**:
```csharp
// Good example in HealthCheckHelper.cs
await Parallel.ForEachAsync(enabledEntities, new ParallelOptions { MaxDegreeOfParallelism = maxParallelism }, async (entity, _) =>
{
    // Parallel health check execution
});
```

## 12. Configuration Loading

**Issue**: Configuration deserialization with multiple converters

- **Location**: `RuntimeConfigLoader.cs`
- **Problem**: Multiple JSON converter instances created
- **Recommendation**:
  - Reuse `JsonSerializerOptions` instances
  - Cache deserialized configuration objects
  - Use source generators for JSON serialization (.NET 6+)

## 13. Retry Policy

**Issue**: Exponential backoff creates new TimeSpan on each retry

- **Location**: `QueryExecutor.cs`
- **Problem**: `Math.Pow(2, attempt)` calculated each time
- **Recommendation**:
  - Pre-calculate retry delays
  - Use constant array of delays
  - Consider jittered exponential backoff

**Example**:
```csharp
// Current implementation in QueryExecutor.cs
_retryPolicyAsync = Policy
    .Handle<DbException>(DbExceptionParser.IsTransientException)
    .WaitAndRetryAsync(
        retryCount: _maxRetryCount,
        sleepDurationProvider: (attempt) => TimeSpan.FromSeconds(Math.Pow(2, attempt)),
        onRetry: (exception, backOffTime) =>
        {
            QueryExecutorLogger.LogError(exception: exception, message: "Error during query execution, retrying.");
        });
```

## 14. Memory Pooling

**Positive**: Already using `ArrayPoolWriter` for JSON operations (excellent!)

- **Location**: `ArrayPoolWriter.cs`, `JsonObjectExtensions.cs`
- **Recommendation**: Extend this pattern to other areas:
  - Query parameter collections
  - Temporary buffers in query builders
  - Response formatting

## 15. Database Query Execution

**Issue**: Sequential access mode not always used optimally

- **Location**: `QueryExecutor.cs`
- **Problem**: `CommandBehavior.SequentialAccess` only used when max response size is enabled
- **Recommendation**:
  - Use sequential access by default for large result sets
  - Implement streaming for large responses
  - Consider read-ahead buffering

## 16. Cosmos DB Pagination

**Issue**: Manual enumeration of results

- **Location**: `CosmosQueryEngine.cs`
- **Problem**: Creating intermediate `JArray` for pagination
- **Recommendation**:
  - Stream results directly
  - Use async enumeration
  - Reduce intermediate allocations

## 17. Telemetry & Logging

**Issue**: Excessive logger factory creation

- **Location**: `Startup.cs` - multiple singleton logger registrations
- **Problem**: Each logger type creates its own factory
- **Recommendation**:
  - Use generic `ILogger<T>` injection
  - Reduce custom logger factory implementations
  - Use structured logging with message templates

## 18. OData Parser

**Issue**: EDM model rebuilt frequently

- **Location**: `FilterParser.cs` (ODataParser)
- **Problem**: Model building on each parse operation
- **Recommendation**:
  - Cache EDM models per entity
  - Reuse parser instances
  - Lazy-load models

---

## Priority Recommendations

### High Impact, Low Effort
1. Fix string concatenation in query builders (use StringBuilder consistently)
2. Cache quoted identifiers
3. Reuse JsonSerializerOptions instances
4. Pre-calculate retry delays

### High Impact, Medium Effort
5. Implement query result streaming
6. Optimize service lifetimes in DI container
7. Add object pooling for frequently-created objects
8. Implement incremental GraphQL schema updates

### High Impact, High Effort
9. Implement query plan caching
10. Add parallel query execution for independent subqueries
11. Optimize Cosmos DB result enumeration
12. Implement comprehensive benchmarking suite

---

## Next Steps

1. **Benchmarking**: Establish baseline performance metrics before implementing optimizations
2. **Profiling**: Use tools like dotTrace, PerfView, or BenchmarkDotNet to identify actual bottlenecks
3. **Incremental Implementation**: Implement optimizations one at a time and measure impact
4. **Testing**: Ensure all optimizations maintain correctness with comprehensive test coverage

---

*Document generated: 2026-01-26*

