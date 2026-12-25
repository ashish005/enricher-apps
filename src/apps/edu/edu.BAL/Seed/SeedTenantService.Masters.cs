using Edu.BAL.Seed.Catalogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using IMS.Enums;
using Shared.Core;
using Edu.CoreEntities;

namespace Edu.BAL.Services;

public sealed partial class SeedTenantService
{
    public async Task SeedGlobalMastersAsync(SeedTenantReq request, CancellationToken ct = default)
    {
        var orgId = request.OrgId;

        var modes = await db.Set<StudyModeType>()
            .Where(x => x.OrgUnitId == orgId)
            .ToListAsync(ct);
        var modesByName = modes.ToDictionary(x => x.Name, x => x, StringComparer.OrdinalIgnoreCase);

        foreach (var def in EduMasterCatalog.StudyModes)
        {
            if (modesByName.TryGetValue(def.Name, out var mode))
            {
                mode.IsDefault = def.IsDefault;
                mode.SortOrder = def.SortOrder;
                continue;
            }

            var modeEntity = new StudyModeType
            {
                OrgUnitId = orgId,
                Name = def.Name,
                IsDefault = def.IsDefault,
                SortOrder = def.SortOrder
            };
            db.Set<StudyModeType>().Add(modeEntity);
            modesByName[def.Name] = modeEntity;
        }

        var reservations = await db.Set<UserReservationCategoryType>()
            .Where(x => x.OrgUnitId == orgId)
            .ToListAsync(ct);
        var reservationsByName = reservations
            .ToDictionary(x => x.Name ?? string.Empty, x => x, StringComparer.OrdinalIgnoreCase);

        foreach (var def in EduMasterCatalog.ReservationCategories)
        {
            if (reservationsByName.TryGetValue(def.Name, out var category))
            {
                continue;
            }

            var categoryEntity = new UserReservationCategoryType { OrgUnitId = orgId, Name = def.Name };
            db.Set<UserReservationCategoryType>().Add(categoryEntity);
            reservationsByName[def.Name] = categoryEntity;
        }

        await db.SaveChangesAsync(ct);
        logger.LogInformation("Seeded global edu masters for org {OrgId}", orgId);
    }

    public async Task SeedCountryMastersAsync(SeedTenantReq request, int countryId, CancellationToken ct = default)
    {
        var orgId = request.OrgId;

        var levels = await db.Set<StudyLevelType>()
            .Where(x => x.OrgUnitId == orgId && x.CountryId == countryId)
            .ToListAsync(ct);
        var levelsByName = levels.ToDictionary(x => x.Name, x => x, StringComparer.OrdinalIgnoreCase);

        foreach (var def in EduMasterCatalog.StudyLevels)
        {
            if (levelsByName.TryGetValue(def.Name, out var level))
            {
                level.SortOrder = def.SortOrder;
                continue;
            }

            var levelEntity = new StudyLevelType
            {
                OrgUnitId = orgId,
                Name = def.Name,
                MasterType = "StudyLevel",
                CountryId = countryId,
                SortOrder = def.SortOrder
            };
            db.Set<StudyLevelType>().Add(levelEntity);
            levelsByName[def.Name] = levelEntity;
        }

        await db.SaveChangesAsync(ct);

        var programs = await db.Set<StudyProgramType>()
            .Where(x => x.OrgUnitId == orgId && x.CountryId == countryId)
            .ToListAsync(ct);
        var programsByKey = programs.ToDictionary(x => (x.StudyLevelId, x.Name), x => x);

        foreach (var def in EduMasterCatalog.CountryStudyPrograms.Where(p => p.CountryId == countryId))
        {
            if (!levelsByName.TryGetValue(def.LevelName, out var level))
            {
                continue;
            }

            var key = (level.Id, def.Name);
            if (programsByKey.TryGetValue(key, out var program))
            {
                continue;
            }

            var programEntity = new StudyProgramType
            {
                OrgUnitId = orgId,
                Name = def.Name,
                StudyLevelId = level.Id,
                CountryId = countryId
            };
            db.Set<StudyProgramType>().Add(programEntity);
            programsByKey[key] = programEntity;
        }

        var streams = await db.Set<StudyStreamType>()
            .Where(x => x.OrgUnitId == orgId && x.CountryId == countryId)
            .ToListAsync(ct);
        var streamsByName = streams.ToDictionary(x => x.Name, x => x, StringComparer.OrdinalIgnoreCase);

        foreach (var def in EduMasterCatalog.StudyStreams)
        {
            if (streamsByName.TryGetValue(def.Name, out var stream))
            {
                continue;
            }

            var streamEntity = new StudyStreamType
            {
                OrgUnitId = orgId,
                Name = def.Name,
                MasterType = "StudyStream",
                CountryId = countryId
            };
            db.Set<StudyStreamType>().Add(streamEntity);
            streamsByName[def.Name] = streamEntity;
        }

        var degrees = await db.Set<StudyDegreeType>()
            .Where(x => x.OrgUnitId == orgId && x.CountryId == countryId)
            .ToListAsync(ct);
        var degreesByName = degrees.ToDictionary(x => x.Name, x => x, StringComparer.OrdinalIgnoreCase);

        foreach (var def in EduMasterCatalog.StudyDegrees)
        {
            if (degreesByName.TryGetValue(def.Name, out var degree))
            {
                continue;
            }

            var degreeEntity = new StudyDegreeType
            {
                OrgUnitId = orgId,
                Name = def.Name,
                MasterType = "StudyDegree",
                CountryId = countryId
            };
            db.Set<StudyDegreeType>().Add(degreeEntity);
            degreesByName[def.Name] = degreeEntity;
        }

        var boards = await db.Set<StudyBoardType>()
            .Where(x => x.OrgUnitId == orgId)
            .ToListAsync(ct);
        var boardsByShortName = boards.ToDictionary(x => x.ShortName, x => x, StringComparer.OrdinalIgnoreCase);

        foreach (var def in EduMasterCatalog.StudyBoards.Where(b => b.CountryId == countryId))
        {
            if (boardsByShortName.TryGetValue(def.ShortName, out var board))
            {
                continue;
            }

            var boardEntity = new StudyBoardType
            {
                OrgUnitId = orgId,
                Name = def.Name,
                ShortName = def.ShortName,
                IsJuniorBoard = def.IsJuniorBoard,
                IsSeniorBoard = def.IsSeniorBoard,
                IsGraduateBoard = false,
                CountryId = def.CountryId
            };
            db.Set<StudyBoardType>().Add(boardEntity);
            boardsByShortName[def.ShortName] = boardEntity;
        }

        await SeedFeeTypesAsync(request, countryId, ct);

        await db.SaveChangesAsync(ct);
        logger.LogInformation("Seeded country edu masters for org {OrgId} (country {CountryId})", orgId, countryId);
    }

    public async Task SeedFeeTypesAsync(SeedTenantReq request, int countryId, CancellationToken ct = default)
    {
        var orgId = request.OrgId;

        var existing = await db.Set<FeeType>()
            .Where(x => x.OrgUnitId == orgId)
            .ToListAsync(ct);
        var existingByName = existing.ToDictionary(x => x.Name, x => x, StringComparer.OrdinalIgnoreCase);

        foreach (var def in EduMasterCatalog.FeeTypes.Where(f => f.CountryId == countryId))
        {
            if (existingByName.TryGetValue(def.Name, out var feeType))
            {
                continue;
            }

            var entity = new FeeType
            {
                OrgUnitId = orgId,
                CountryId = countryId,
                Name = def.Name,
                IsRefundable = def.IsRefundable,
                ExternalAccountRef = def.ExternalAccountRef,
                SortOrder = def.SortOrder,
                Amount = def.Amount,
                TaxAmount = def.TaxAmount,
                DepositDurationType = Enum.Parse<DepositDurationTypeEnum>(def.DepositDurationType!),
                DefaultDay = def.DefaultDay,
                DefaultMonth = def.DefaultMonth,
                FrequencyType = Enum.Parse<FeeFrequencyTypeEnum>(def.FrequencyType)
            };
            db.Set<FeeType>().Add(entity);
        }

        await db.SaveChangesAsync(ct);
        logger.LogInformation("Seeded fee types for org {OrgId} (country {CountryId})", orgId, countryId);
    }

    public async Task SeedDemoAsync(SeedTenantReq request, int countryId, CancellationToken ct = default)
    {
        var orgId = request.OrgId;

        var existingSession = await db.Set<OrgSession>()
            .FirstOrDefaultAsync(s => s.OrgUnitId == orgId && s.Name == "2026-27", ct);
        if (existingSession is null)
        {
            existingSession = new OrgSession
            {
                OrgUnitId = orgId,
                Name = "2026-27",
                StartDate = new DateTime(2026, 4, 1),
                EndDate = new DateTime(2027, 3, 31)
            };
            db.Set<OrgSession>().Add(existingSession);
            await db.SaveChangesAsync(ct);
        }

        var existingBatch = await db.Set<OrgBatch>()
            .FirstOrDefaultAsync(b => b.OrgUnitId == orgId && b.Name == "Grade 10 - 2026-27", ct);
        if (existingBatch is null)
        {
            existingBatch = new OrgBatch
            {
                OrgUnitId = orgId,
                OrgBranchId = request.OrgBranchId,
                Name = "Grade 10 - 2026-27",
                StartDate = new DateTime(2026, 4, 1),
                OrgSessionId = existingSession.Id,
                StudyModeTypeId = await GetStudyModeTypeId(orgId, "Regular", ct),
                IsDemo = true
            };
            db.Set<OrgBatch>().Add(existingBatch);
            await db.SaveChangesAsync(ct);
        }

        var existingClass = await db.Set<OrgClass>()
            .FirstOrDefaultAsync(c => c.OrgUnitId == orgId && c.Name == "Section A", ct);
        if (existingClass is null)
        {
            existingClass = new OrgClass
            {
                OrgUnitId = orgId,
                OrgBranchId = request.OrgBranchId,
                Name = "Section A",
                StudyModeTypeId = await GetStudyModeTypeId(orgId, "Regular", ct),
                IsDemo = true
            };
            db.Set<OrgClass>().Add(existingClass);
            await db.SaveChangesAsync(ct);
        }

        var existingSection = await db.Set<OrgClassSection>()
            .FirstOrDefaultAsync(s => s.OrgUnitId == orgId && s.Name == "A-1", ct);
        if (existingSection is null)
        {
            existingSection = new OrgClassSection
            {
                OrgUnitId = orgId,
                OrgClassId = existingClass.Id,
                Name = "A-1",
                IsDemo = true
            };
            db.Set<OrgClassSection>().Add(existingSection);
            await db.SaveChangesAsync(ct);
        }

        var level = await db.Set<StudyLevelType>()
            .FirstOrDefaultAsync(l => l.OrgUnitId == orgId && l.CountryId == countryId && l.Name == "Secondary", ct);
        var program = level is not null
            ? await db.Set<StudyProgramType>()
                .FirstOrDefaultAsync(p => p.OrgUnitId == orgId && p.CountryId == countryId && p.StudyLevelId == level.Id && p.Name == "High School", ct)
            : null;
        var stream = await db.Set<StudyStreamType>()
            .FirstOrDefaultAsync(s => s.OrgUnitId == orgId && s.CountryId == countryId && s.Name == "Science", ct);
        var degree = await db.Set<StudyDegreeType>()
            .FirstOrDefaultAsync(d => d.OrgUnitId == orgId && d.CountryId == countryId && d.Name == "B.Sc.", ct);

        if (level is not null && program is not null && stream is not null && degree is not null)
        {
            var existingCourse = await db.Set<Course>()
                .FirstOrDefaultAsync(c => c.OrgUnitId == orgId && c.Name == "Grade 10 Science", ct);
            if (existingCourse is null)
            {
                db.Set<Course>().Add(new Course
                {
                    OrgUnitId = orgId,
                    Name = "Grade 10 Science",
                    CountryId = countryId,
                    StudyLevelId = level.Id,
                    StudyStreamId = stream.Id,
                    StudyDegreeId = degree.Id,
                    StudyProgramId = program.Id,
                    Eligibility = StudyQualification.HigherSecondary,
                    Division = StudyDivision.First,
                    DurationType = DurationType.FullTime,
                    DurationTerm = StudyDurationTerm.Year,
                    Duration = 1,
                    IsDemo = true
                });
                await db.SaveChangesAsync(ct);
            }
        }

        logger.LogInformation("Seeded demo data for org {OrgId} (country {CountryId})", orgId, countryId);
    }

    private async Task<int> GetStudyModeTypeId(Guid orgId, string name, CancellationToken ct)
    {
        var mode = await db.Set<StudyModeType>()
            .FirstOrDefaultAsync(m => m.OrgUnitId == orgId && m.Name == name, ct);
        return mode?.Id ?? 1;
    }
}
