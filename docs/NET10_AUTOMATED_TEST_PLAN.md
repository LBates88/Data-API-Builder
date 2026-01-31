# .NET 10 Migration - Automated Test Plan

**Date:** 2026-01-31  
**Purpose:** Validate Data API Builder functionality on .NET 10 through automated testing  
**Scope:** End-to-end validation without manual intervention

---

## Overview

This test plan leverages existing automated test infrastructure to validate the .NET 10 migration. All tests are automated and can be executed via command line.

---

## Test Categories

### 1. Unit Tests (Already Executed ✅)

**Status:** COMPLETE  
**Results:** 885/898 passing (98.6%)  
**Command:**
```bash
dotnet test src/Service.Tests/Azure.DataApiBuilder.Service.Tests.csproj \
  --filter "TestCategory!=CosmosDb_NoSql&TestCategory!=MsSql&TestCategory!=PostgreSql&TestCategory!=MySql&TestCategory!=DwSql" \
  --configuration Release
```

**Coverage:**
- ✅ Configuration parsing and validation
- ✅ Authentication and authorization logic
- ✅ GraphQL schema generation
- ✅ REST API routing
- ✅ Caching functionality
- ✅ Hot reload mechanisms
- ✅ Telemetry and logging

**Failures:** 13 pre-existing port resolution issues (not .NET 10 related)

---

### 2. CLI End-to-End Tests

**Status:** PENDING  
**Location:** `src/Cli.Tests/EndToEndTests.cs`  
**Command:**
```bash
dotnet test src/Cli.Tests/Azure.DataApiBuilder.Cli.Tests.csproj --configuration Release
```

**Test Coverage:**
- `dab --version` - Version display
- `dab --help` - Help text display
- `dab init` - Configuration file creation
- `dab add` - Entity addition to config
- `dab update` - Entity modification
- `dab start` - Service startup

**Expected Tests:** ~50+ tests covering all CLI verbs and options

---

### 3. CLI Smoke Tests

**Status:** PENDING  
**Location:** `scripts/dab-smoke-test-script.ps1`  
**Command:**
```bash
# First build the CLI
dotnet publish src/Cli/Cli.csproj -c Release -o out/publish/Release/linux-x64 --runtime linux-x64

# Then run smoke tests
pwsh scripts/dab-smoke-test-script.ps1 \
  -BuildConfiguration Release \
  -BuildOutputDir out \
  -OsName Linux \
  -DabVersion 1.7
```

**Test Coverage:**
- ✅ Version check
- ✅ Help window display
- ✅ Config file generation
- ✅ Schema path validation

---

### 4. Build Validation

**Status:** COMPLETE ✅  
**Command:**
```bash
dotnet build src/Azure.DataApiBuilder.sln --configuration Release
```

**Results:**
- ✅ 0 Errors
- ⚠️ 24 Warnings (NuGet - suppressed and acceptable)
- ✅ All 11 projects build successfully

---

### 5. Package Restore Validation

**Status:** COMPLETE ✅  
**Command:**
```bash
dotnet restore src/Azure.DataApiBuilder.sln
```

**Results:**
- ✅ All packages restored successfully
- ✅ No dependency conflicts
- ✅ .NET 10 SDK compatibility confirmed

---

## Test Execution Plan

### Phase 1: CLI Tests (Automated)
```bash
# Execute all CLI tests
dotnet test src/Cli.Tests/Azure.DataApiBuilder.Cli.Tests.csproj \
  --configuration Release \
  --logger "console;verbosity=normal" \
  --logger "trx;LogFileName=cli-tests.trx"
```

### Phase 2: Smoke Tests (Automated)
```bash
# Build CLI for smoke testing
dotnet publish src/Cli/Cli.csproj -c Release -o out/publish/Release/linux-x64 --runtime linux-x64

# Run smoke tests
pwsh scripts/dab-smoke-test-script.ps1 \
  -BuildConfiguration Release \
  -BuildOutputDir out \
  -OsName Linux \
  -DabVersion 1.7
```

### Phase 3: Integration Tests (Optional - Requires Database)
```bash
# These require database setup and are out of scope for basic .NET 10 validation
# - MsSql tests: dotnet test --filter "TestCategory=MsSql"
# - PostgreSql tests: dotnet test --filter "TestCategory=PostgreSql"
# - MySql tests: dotnet test --filter "TestCategory=MySql"
# - CosmosDb tests: dotnet test --filter "TestCategory=CosmosDb_NoSql"
```

---

## Success Criteria

### Must Pass (Blocking)
- [x] Build completes with 0 errors ✅
- [ ] CLI end-to-end tests pass (>95%)
- [ ] Smoke tests pass (100%)
- [x] Unit tests pass (>95%) ✅ - Currently 98.6%

### Should Pass (Non-Blocking)
- [ ] Integration tests with databases (requires setup)
- [ ] Docker container builds and runs
- [ ] Performance benchmarks (no regression)

---

## Test Results Location

All test results will be saved to:
- `docs/NET10_TEST_RESULTS.md` - Comprehensive results
- `test-results/cli-tests.trx` - CLI test results (TRX format)
- `test-results/smoke-tests.log` - Smoke test output

---

## Rollback Criteria

If any of the following occur, the .NET 10 migration should be rolled back:
- CLI end-to-end tests <90% pass rate
- Smoke tests fail
- Critical functionality broken (init, add, start commands)

---

## Next Steps

1. Execute CLI end-to-end tests
2. Execute smoke tests
3. Document all results
4. Update migration plan with findings
5. Mark Phase 3 as complete if all tests pass

