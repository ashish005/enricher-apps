# Plan: Create Per-Service Solution Files (All 5 Services)

## Goal
Create 5 solution files (one per service) in `src/apps/<service>/<service>.sln` to simplify Solution Explorer when working on a single service.

## Actual Structure
```
enricher-apps/
  src/
    apps/
      edu/       edu.Api, edu.BAL, edu.Core, edu.Infra, edu.Migrations, edu.Worker
      rms/       rms.Api, rms.BAL, rms.Core, rms.Infra, rms.Migrations, rms.Worker
      hms/       hms.Api, hms.BAL, hms.Core, hms.Infra, hms.Migrations, hms.Worker
      tms/       tms.Api, tms.BAL, tms.Core, tms.Infra, tms.Migrations, tms.Worker
      enricher/  Enricher.Api, Enricher.BAL, Enricher.Core, Enricher.Infra, Enricher.Migrations, Enricher.Worker
    shared/
      Shared.Core, Shared.Infra, Shared.App, Shared.BAL
```

## Solution File Pattern
Each `<service>.sln` (placed in `src/apps/<service>/`) includes:
- 6 service projects (Core, BAL, Infra, Api, Worker, Migrations)
- 4 shared projects (referenced via relative paths: `..\shared\Shared.Core\Shared.Core.csproj`, etc.)

## Project GUIDs (from original solution pattern)
- edu: `{21111111-1111-1111-1111-111111111101-06}`
- rms: `{31111111-1111-1111-1111-111111111101-06}`
- hms: `{41111111-1111-1111-1111-111111111101-06}`
- tms: `{51111111-1111-1111-1111-111111111101-06}`
- enricher: `{61111111-1111-1111-1111-111111111101-06}`
- Shared: `{11111111-1111-1111-1111-111111111101-04}`

## Files to Create
1. `enricher-apps/src/apps/edu/edu.sln`
2. `enricher-apps/src/apps/rms/rms.sln`
3. `enricher-apps/src/apps/hms/hms.sln`
4. `enricher-apps/src/apps/tms/tms.sln`
5. `enricher-apps/src/apps/enricher/enricher.sln`

## Shared Solution (Optional)
- `enricher-apps/src/shared/Shared.sln` (4 shared projects only)

## Validation
```bash
dotnet build enricher-apps/src/apps/edu/edu.sln
dotnet build enricher-apps/src/apps/rms/rms.sln
dotnet build enricher-apps/src/apps/hms/hms.sln
dotnet build enricher-apps/src/apps/tms/tms.sln
dotnet build enricher-apps/src/apps/enricher/enricher.sln
```