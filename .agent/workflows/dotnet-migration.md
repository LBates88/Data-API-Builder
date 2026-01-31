---
description: .NET 10 migration workflow with auto-approved commands
---

// turbo-all

# .NET 10 Migration Workflow

This workflow covers the ASPDEPR008 refactoring and .NET 10 migration tasks.

## Common Commands

1. Build the solution
```bash
dotnet build src/Azure.DataApiBuilder.sln
```

2. Run tests with a filter
```bash
dotnet test src/Service.Tests/Azure.DataApiBuilder.Service.Tests.csproj --filter "TestCategory=Task1"
```

3. Git operations
```bash
git add <files>
git commit -m "message"
git status
```

4. Restore packages
```bash
dotnet restore src/Azure.DataApiBuilder.sln
```

## Notes

The `// turbo-all` annotation at the top enables auto-approval for all `run_command` operations in this workflow context.
