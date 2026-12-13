using Edu.BAL.Seed.Catalogs;
using Edu.Infra.Persistence;
using IMS.CoreEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Core.Domains;

namespace Edu.BAL.Seed;

/// <summary>
/// Catalog-way master seeder (mirrors enricher-ai-extension's Seeder pattern):
/// syncs <see cref="EduMasterCatalog"/> definitions into per-org master rows by
/// natural key (normalized Name). Insert-missing only: org-edited values are never
/// overwritten and nothing is deleted (catalog evolution is prospective via seeding
/// new rows for newly onboarded orgs). Runs under system-for-tenant context, so
/// every query scopes explicitly by OrgUnitId.
/// </summary>
public interface IEduMasterSeeder
{
    Task SeedOrgAsync(Guid orgUnitId, CancellationToken ct = default);
}

public sealed class EduMasterSeeder(AppDbContext db, ILogger<EduMasterSeeder> logger) : IEduMasterSeeder
{
    public async Task SeedOrgAsync(Guid orgUnitId, CancellationToken ct = default)
    {
        EduMasterCatalog.ValidateCatalog();

        await SyncNamedAsync<UserGenderType>(orgUnitId, EduMasterCatalog.Genders,
            name => new UserGenderType { Name = name }, e => e.Name, ct);
        await SyncNamedAsync<UserMaritalStatusType>(orgUnitId, EduMasterCatalog.MaritalStatuses,
            name => new UserMaritalStatusType { Name = name }, e => e.Name, ct);
        await SyncNamedAsync<BloodGroup>(orgUnitId, EduMasterCatalog.BloodGroups,
            name => new BloodGroup { Name = name }, e => e.Name, ct);
        await SyncNamedAsync<UserReservationCategoryType>(orgUnitId, EduMasterCatalog.ReservationCategories,
            name => new UserReservationCategoryType { Name = name }, e => e.Name, ct);
        await SyncNamedAsync<FrequencyType>(orgUnitId, EduMasterCatalog.FrequencyTypes,
            name => new FrequencyType { Name = name }, e => e.Name, ct);

        await SyncModesAsync(orgUnitId, ct);
        var levelsByName = await SyncLevelsAsync(orgUnitId, ct);
        await SyncProgramsAsync(orgUnitId, levelsByName, ct);
        await SyncNamedAsync<StudyStreamType>(orgUnitId, EduMasterCatalog.StudyStreams,
            name => new StudyStreamType { Name = name, MasterType = "Stream", CountryId = 0 }, e => e.Name, ct);
        await SyncNamedAsync<StudyDegreeType>(orgUnitId, EduMasterCatalog.StudyDegrees,
            name => new StudyDegreeType { Name = name, MasterType = "Degree", CountryId = 0 }, e => e.Name, ct);
        await SyncBoardsAsync(orgUnitId, ct);

        await db.SaveChangesAsync(ct);
        logger.LogInformation("Edu master seed completed for org {OrgId}", orgUnitId);
    }

    private async Task SyncNamedAsync<T>(Guid orgUnitId, IReadOnlyList<NamedMasterDefinition> definitions,
        Func<string, T> create, Func<T, string?> nameOf, CancellationToken ct)
        where T : OrgEntityAudit
    {
        var existing = await LoadByNameAsync<T>(orgUnitId, nameOf, ct);
        foreach (var definition in definitions)
        {
            if (existing.ContainsKey(Normalize(definition.Name))) continue;
            var entity = create(definition.Name);
            entity.OrgUnitId = orgUnitId;
            entity.IsActive = true;
            db.Set<T>().Add(entity);
            existing[Normalize(definition.Name)] = entity;
        }
    }

    private async Task SyncModesAsync(Guid orgUnitId, CancellationToken ct)
    {
        var existing = await LoadByNameAsync<StudyModeType>(orgUnitId, e => e.Name, ct);
        foreach (var definition in EduMasterCatalog.StudyModes)
        {
            if (existing.ContainsKey(Normalize(definition.Name))) continue;
            var entity = new StudyModeType
            {
                Name = definition.Name,
                IsDefault = definition.IsDefault,
                SortOrder = definition.SortOrder,
                OrgUnitId = orgUnitId,
                IsActive = true,
            };
            db.StudyModeTypes.Add(entity);
            existing[Normalize(definition.Name)] = entity;
        }
    }

    private async Task<Dictionary<string, StudyLevelType>> SyncLevelsAsync(Guid orgUnitId, CancellationToken ct)
    {
        var existing = await LoadByNameAsync<StudyLevelType>(orgUnitId, e => e.Name, ct);
        foreach (var definition in EduMasterCatalog.StudyLevels)
        {
            if (existing.ContainsKey(Normalize(definition.Name))) continue;
            var entity = new StudyLevelType
            {
                Name = definition.Name,
                MasterType = "Level",
                CountryId = 0,
                SortOrder = definition.SortOrder,
                OrgUnitId = orgUnitId,
                IsActive = true,
            };
            db.StudyLevelTypes.Add(entity);
            existing[Normalize(definition.Name)] = entity;
        }
        return existing;
    }

    private async Task SyncProgramsAsync(Guid orgUnitId, Dictionary<string, StudyLevelType> levelsByName, CancellationToken ct)
    {
        var existing = await LoadByNameAsync<StudyProgramType>(orgUnitId, e => e.Name, ct);
        foreach (var definition in EduMasterCatalog.StudyPrograms)
        {
            if (existing.ContainsKey(Normalize(definition.Name))) continue;
            if (!levelsByName.TryGetValue(Normalize(definition.LevelName), out var level))
            {
                logger.LogWarning("Skipping program '{Program}' — level '{Level}' unavailable for org {OrgId}",
                    definition.Name, definition.LevelName, orgUnitId);
                continue;
            }
            var entity = new StudyProgramType
            {
                Name = definition.Name,
                StudyLevel = level,
                CountryId = 0,
                OrgUnitId = orgUnitId,
                IsActive = true,
            };
            db.StudyProgramTypes.Add(entity);
            existing[Normalize(definition.Name)] = entity;
        }
    }

    private async Task SyncBoardsAsync(Guid orgUnitId, CancellationToken ct)
    {
        var existing = await LoadByNameAsync<StudyBoardType>(orgUnitId, e => e.ShortName, ct);
        foreach (var definition in EduMasterCatalog.StudyBoards)
        {
            if (existing.ContainsKey(Normalize(definition.ShortName))) continue;
            var entity = new StudyBoardType
            {
                Name = definition.Name,
                ShortName = definition.ShortName,
                IsJuniorBoard = definition.IsJuniorBoard,
                IsSeniorBoard = definition.IsSeniorBoard,
                IsGraduateBoard = false,
                CountryId = definition.CountryId,
                OrgUnitId = orgUnitId,
                IsActive = true,
            };
            db.StudyBoardTypes.Add(entity);
            existing[Normalize(definition.ShortName)] = entity;
        }
    }

    private async Task<Dictionary<string, T>> LoadByNameAsync<T>(Guid orgUnitId, Func<T, string?> nameOf, CancellationToken ct)
        where T : OrgEntityAudit
    {
        var rows = await db.Set<T>()
            .Where(e => e.OrgUnitId == orgUnitId && !e.IsDeleted)
            .ToListAsync(ct);
        var result = new Dictionary<string, T>(StringComparer.OrdinalIgnoreCase);
        foreach (var row in rows)
        {
            var name = nameOf(row);
            if (!string.IsNullOrWhiteSpace(name)) result[Normalize(name)] = row;
        }
        return result;
    }

    private static string Normalize(string value) => value.Trim();
}
