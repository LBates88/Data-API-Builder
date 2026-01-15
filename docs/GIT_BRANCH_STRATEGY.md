# Git Branch Strategy - .NET 10 Migration

This document tracks the branch structure and merge order for the .NET 10 migration project.

---

## Branch Overview

```
main
 └── feature/dotnet10-migration (Phase 1 complete)
      └── feature/dotnet10-migration/aspdepr008-refactor (to be created)
```

---

## Branch Details

### 1. `main`

| Property | Value |
|----------|-------|
| **Status** | Stable, .NET 8 |
| **Purpose** | Production-ready code |
| **Do not merge until** | All migration phases complete and tested |

---

### 2. `feature/dotnet10-migration`

| Property | Value |
|----------|-------|
| **Status** | ✅ Phase 1 Complete |
| **Created from** | `main` |
| **Purpose** | Main .NET 10 migration branch |
| **Merge into** | `main` (when all phases complete) |

**Completed work:**
- [x] Updated `global.json` to SDK 10.0.102
- [x] Updated `Directory.Packages.props` with .NET 10 package versions
- [x] Created migration plan documentation
- [x] Created Phase 1 validation tests

**Pending work:**
- [ ] Phase 2: Update target frameworks (blocked by ASPDEPR008 fixes)
- [ ] Phase 3: Verification
- [ ] Phase 4: Deployment artifacts
- [ ] Phase 5: Documentation

---

### 3. `feature/dotnet10-migration/aspdepr008-refactor`

| Property | Value |
|----------|-------|
| **Status** | 🔲 To Be Created |
| **Created from** | `feature/dotnet10-migration` |
| **Purpose** | Refactor deprecated WebHost and TestServer APIs |
| **Merge into** | `feature/dotnet10-migration` |

**Scope of work:**
- [ ] Refactor `Program.cs` to replace `WebHost.CreateDefaultBuilder()` with `WebApplication.CreateBuilder()`
- [ ] Update test infrastructure to use `WebApplicationFactory<T>`
- [ ] Update 80+ test file locations using deprecated `TestServer(IWebHostBuilder)`
- [ ] Verify all tests pass on .NET 8 after refactoring

**Files to modify:**
- `src/Service/Program.cs`
- `src/Service.Tests/Configuration/ConfigurationTests.cs` (50+ changes)
- `src/Service.Tests/Configuration/CorsUnitTests.cs`
- `src/Service.Tests/Configuration/CorrelationIdTests.cs`
- `src/Service.Tests/Configuration/HealthEndpointTests.cs`
- `src/Service.Tests/Configuration/HealthEndpointRolesTests.cs`
- `src/Service.Tests/Configuration/LoadConfigViaEndpoint.cs`
- `src/Service.Tests/Authentication/*.cs` (4 files)
- `src/Service.Tests/CosmosTests/*.cs` (3 files)
- `src/Service.Tests/SqlTests/*.cs` (2 files)
- `src/Service.Tests/OpenApiDocumentor/OpenApiTestBootstrap.cs`

---

## Merge Order

When the migration is complete, merge branches in this order:

```
Step 1: feature/dotnet10-migration/aspdepr008-refactor → feature/dotnet10-migration
Step 2: feature/dotnet10-migration → main
```

### Detailed Merge Steps

#### Step 1: Merge ASPDEPR008 fixes into migration branch

```bash
# On feature/dotnet10-migration branch
git checkout feature/dotnet10-migration
git merge feature/dotnet10-migration/aspdepr008-refactor

# Resolve any conflicts
# Run tests to verify
dotnet test src/Azure.DataApiBuilder.sln

# If all tests pass, continue with Phase 2
```

#### Step 2: After all phases complete, merge to main

```bash
# On main branch
git checkout main
git merge feature/dotnet10-migration

# Run full test suite
dotnet test src/Azure.DataApiBuilder.sln

# If all tests pass, push
git push origin main
```

---

## Branch Cleanup

After successful merges, delete feature branches:

```bash
# After Step 1
git branch -d feature/dotnet10-migration/aspdepr008-refactor

# After Step 2
git branch -d feature/dotnet10-migration
```

---

## Current Status

| Branch | Status | Last Updated |
|--------|--------|--------------|
| `main` | Stable (.NET 8) | - |
| `feature/dotnet10-migration` | Phase 1 Complete | 2026-01-15 |
| `feature/dotnet10-migration/aspdepr008-refactor` | Not Created | - |

---

## Related Documentation

- [DOTNET10_MIGRATION_PLAN.md](./DOTNET10_MIGRATION_PLAN.md) - Overall migration phases
- [ASPDEPR008_ANALYSIS.md](./ASPDEPR008_ANALYSIS.md) - Deprecated API analysis

---

## Notes

- All refactoring on the `aspdepr008-refactor` branch should be done while still targeting .NET 8
- This ensures tests can run and validate the refactoring before changing target frameworks
- Only after the deprecated API refactoring is complete and merged should Phase 2 (target framework changes) proceed
