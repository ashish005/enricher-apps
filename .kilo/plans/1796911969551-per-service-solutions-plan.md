# Plan: Per-Service Solution Files

## Goal
Split the single `enricher-apps.sln` (70+ projects) into manageable per-folder solutions while keeping the root solution for CI/CD.

## Current Structure
```
enricher-apps.sln (70 projects)
├── Shared/           4 projects
├── Services/edu/     6 projects
├── Services/rms/     6 projects
├── Services/hms/     6 projects
├── Services/tms/     6 projects
└── Services/enricher/ 6 projects
```

## Target Structure
```
enricher-apps.sln              ← Root: all 70 projects (CI/CD, full build)
Shared/Shared.sln              ← 4 Shared projects
Services/edu/edu.sln           ← 6 edu projects + 4 Shared projects
Services/rms/rms.sln           ← 6 rms projects + 4 Shared projects
Services/hms/hms.sln           ← 6 hms projects + 4 Shared projects
Services/tms/tms.sln           ← 6 tms projects + 4 Shared projects
Services/enricher/enricher.sln ← 6 enricher projects + 4 Shared projects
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
dotnet build Services/edu/edu.sln
dotnet build Services/rms/rms.sln
dotnet build Services/hms/hms.sln
dotnet build Services/tms/tms.sln
dotnet build Services/enricher/enricher.sln
dotnet build enricher-apps.sln  # Root still works
```

## Benefits
- Developers open only the solution for the service they're working on (faster load, less noise)
- Root solution remains for full builds/CI
- No runtime or deployment impact
- Zero code changes - only solution file organization