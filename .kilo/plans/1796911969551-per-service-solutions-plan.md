# Plan: Per-Service Solution Files

## Goal
Split the single `enricher-apps.sln` (70+ projects) into manageable per-folder solutions while keeping the root solution for CI/CD.

## Current Structure
```
enricher-apps.sln (70 projects)
├── Shared/           4 projects
├── src/app/edu/     6 projects
├── src/app/rms/     6 projects
├── src/app/hms/     6 projects
└── src/app/tms/     6 projects
```

## Target Structure
```
enricher-apps.sln              ← Root: all 70 projects (CI/CD, full build)
Shared/Shared.sln              ← 4 Shared projects
src/app/edu/edu.sln           ← 6 edu projects + 4 Shared projects
src/app/rms/rms.sln           ← 6 rms projects + 4 Shared projects
src/app/hms/hms.sln           ← 6 hms projects + 4 Shared projects
src/app/tms/tms.sln           ← 6 tms projects + 4 Shared projects
```

## Implementation Steps

### 1. Create Shared/Shared.sln
- Include: Shared.Core, Shared.Infra, Shared.App, Shared.BAL
- No external references

### 2. Create per-service solutions (Services/*/*.sln)
Each service solution includes:
- Its 6 projects (Core, BAL, Infra, Api, Worker, Migrations)
- All 4 Shared projects (as project references)

### 3. Keep root enricher-apps.sln unchanged
- Continue using for `dotnet build`, `dotnet test`, CI/CD pipelines
- No changes needed

## Dependency Handling
- Service projects already reference Shared projects via `<ProjectReference>`
- Adding Shared projects to service solutions makes IntelliSense/navigation work in VS/Rider when opening just the service solution
- No code changes needed - only .sln file creation

## Validation
```bash
# Test each solution builds independently
dotnet build Shared/Shared.sln
dotnet build src/app/edu/edu.sln
dotnet build src/app/rms/rms.sln
dotnet build src/app/hms/hms.sln
dotnet build src/app/tms/tms.sln
dotnet build enricher-apps.sln  # Root still works
```

## Benefits
- Developers open only the solution for the service they're working on (faster load, less noise)
- Root solution remains for full builds/CI
- No runtime or deployment impact
- Zero code changes - only solution file organization