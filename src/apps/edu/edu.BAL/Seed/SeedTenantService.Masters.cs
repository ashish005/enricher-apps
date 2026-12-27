using Edu.BAL.Seed.Catalogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using IMS.Enums;
using Shared.Core;
using Edu.CoreEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Edu.BAL.Services;

public sealed partial class SeedTenantService
{
    private static readonly Guid SystemUserId = Guid.Parse("00000000-0000-0000-0000-000000000001");

    /// <summary>
    /// Matches a row by stable <c>Code</c> first. Rows seeded before codes existed
    /// (Code null) get a one-time upgrade when their display name matches the
    /// catalog name. Returns null when nothing matches — caller creates the row.
    /// </summary>
    private static TEntity? MatchSeedRow<TEntity>(
        IEnumerable<TEntity> rows,
        string code,
        string name,
        Func<TEntity, string?> getCode,
        Func<TEntity, string?> getName,
        Action<TEntity, string> setCode) where TEntity : class
    {
        foreach (var row in rows)
        {
            var rowCode = getCode(row);
            if (!string.IsNullOrWhiteSpace(rowCode) &&
                string.Equals(rowCode.Trim(), code, StringComparison.OrdinalIgnoreCase))
                return row;
        }

        foreach (var row in rows)
        {
            if (string.IsNullOrWhiteSpace(getCode(row)) &&
                string.Equals(getName(row), name, StringComparison.OrdinalIgnoreCase))
            {
                setCode(row, code);
                return row;
            }
        }

        return null;
    }

    /// <summary>Match-or-create a catalog entity, tracking it in <paramref name="rows"/> for later lookups.</summary>
    private TEntity EnsureSeedEntity<TEntity>(
        List<TEntity> rows,
        string code,
        string name,
        Func<TEntity, string?> getCode,
        Func<TEntity, string?> getName,
        Action<TEntity, string> setCode,
        Func<TEntity> factory) where TEntity : class
    {
        var match = MatchSeedRow(rows, code, name, getCode, getName, setCode);
        if (match is not null) return match;

        var entity = factory();
        setCode(entity, code);
        rows.Add(entity);
        db.Set<TEntity>().Add(entity);
        return entity;
    }

    private static Dictionary<string, TEntity> ByCode<TEntity>(
        IEnumerable<TEntity> rows, Func<TEntity, string?> getCode) where TEntity : class =>
        rows.Where(r => !string.IsNullOrWhiteSpace(getCode(r)))
            .GroupBy(r => getCode(r)!.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

    private static TEntity? ByCodeOrNull<TEntity>(
        IReadOnlyDictionary<string, TEntity> map, string code) where TEntity : class =>
        map.TryGetValue(code, out var entity) ? entity : null;

    public async Task SeedGlobalMastersAsync(SeedTenantReq request, CancellationToken ct = default)
    {
        var orgId = request.OrgId;

        var modeRows = await db.Set<StudyModeType>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        foreach (var def in EduMasterCatalog.StudyModes)
        {
            var mode = EnsureSeedEntity(modeRows, def.Code, def.Name,
                e => e.Code, e => e.Name, (e, c) => e.Code = c,
                () => new StudyModeType { Name = def.Name });
            mode.IsDefault = def.IsDefault;
            mode.SortOrder = def.SortOrder;
        }

        var reservationRows = await db.Set<UserReservationCategoryType>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        foreach (var def in EduMasterCatalog.ReservationCategories)
        {
            EnsureSeedEntity(reservationRows, def.Code, def.Name,
                e => e.Code, e => e.Name, (e, c) => e.Code = c,
                () => new UserReservationCategoryType { Name = def.Name });
        }

        await db.SaveChangesAsync(ct);
        logger.LogInformation("Seeded global edu masters for org {OrgId}", orgId);
    }

    public async Task SeedCountryMastersAsync(SeedTenantReq request, CancellationToken ct = default)
    {
        var orgId = request.OrgId;
        string countryCode = request.CountryCode;

        var levelRows = await db.Set<StudyLevelType>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        foreach (var def in EduMasterCatalog.StudyLevels)
        {
            var level = EnsureSeedEntity(levelRows, def.Code, def.Name,
                e => e.Code, e => e.Name, (e, c) => e.Code = c,
                () => new StudyLevelType { Name = def.Name, MasterType = "StudyLevel" });
            level.SortOrder = def.SortOrder;
        }
        await db.SaveChangesAsync(ct);

        var levelByCode = ByCode(levelRows, e => e.Code);

        var programRows = await db.Set<StudyProgramType>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        var countryPrograms = EduMasterCatalog.CountryStudyPrograms
            .Where(p => p.CountryCode == countryCode || p.CountryCode is null)
            .Concat(EduMasterCatalog.StudyPrograms.Where(p =>
                !EduMasterCatalog.CountryStudyPrograms.Any(cp => cp.Code == p.Code && cp.CountryCode == countryCode))
                .Select(p => new CountryStudyProgramDefinition(p.Code, p.LevelCode, p.Name, countryCode)));

        foreach (var def in countryPrograms.DistinctBy(p => p.Code))
        {
            if (!levelByCode.TryGetValue(def.LevelCode, out var level))
            {
                logger.LogWarning("Edu seed: program '{Code}' references unknown level code '{LevelCode}' — skipped", def.Code, def.LevelCode);
                continue;
            }

            EnsureSeedEntity(programRows, def.Code, def.Name,
                e => e.Code, e => e.Name, (e, c) => e.Code = c,
                () => new StudyProgramType { Name = def.Name, StudyLevelId = level.Id });
        }

        var streamRows = await db.Set<StudyStreamType>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        foreach (var def in EduMasterCatalog.StudyStreams)
        {
            EnsureSeedEntity(streamRows, def.Code, def.Name,
                e => e.Code, e => e.Name, (e, c) => e.Code = c,
                () => new StudyStreamType { Name = def.Name, MasterType = "StudyStream" });
        }

        var degreeRows = await db.Set<StudyDegreeType>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        foreach (var def in EduMasterCatalog.StudyDegrees)
        {
            EnsureSeedEntity(degreeRows, def.Code, def.Name,
                e => e.Code, e => e.Name, (e, c) => e.Code = c,
                () => new StudyDegreeType { Name = def.Name, MasterType = "StudyDegree" });
        }

        var boardRows = await db.Set<StudyBoardType>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        foreach (var def in EduMasterCatalog.StudyBoards.Where(b => b.CountryCode == countryCode || b.CountryCode is null))
        {
            EnsureSeedEntity(boardRows, def.Code, def.Name,
                e => e.Code, e => e.Name, (e, c) => e.Code = c,
                () => new StudyBoardType
                {
                    Name = def.Name,
                    ShortName = def.ShortName,
                    IsJuniorBoard = def.IsJuniorBoard,
                    IsSeniorBoard = def.IsSeniorBoard,
                    IsGraduateBoard = false
                });
        }

        await SeedFeeTypesAsync(request, ct);

        await db.SaveChangesAsync(ct);
        logger.LogInformation("Seeded country edu masters for org {OrgId} (country {CountryCode})", orgId, countryCode);
    }

    public async Task SeedFeeTypesAsync(SeedTenantReq request, CancellationToken ct = default)
    {
        var orgId = request.OrgId;
        string countryCode = request.CountryCode;

        var feeTypeRows = await db.Set<FeeType>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        foreach (var def in EduMasterCatalog.FeeTypes.Where(f => f.CountryCode == countryCode || f.CountryCode is null))
        {
            EnsureSeedEntity(feeTypeRows, def.Code, def.Name,
                e => e.Code, e => e.Name, (e, c) => e.Code = c,
                () => new FeeType
                {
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
                });
        }

        await db.SaveChangesAsync(ct);
        logger.LogInformation("Seeded fee types for org {OrgId}", orgId);
    }

    public async Task SeedDemoAsync(SeedTenantReq request, CancellationToken ct = default)
    {
        if (!request.EnableDemo)
        {
            logger.LogDebug("Demo data seeding disabled (EnableDemo=false) for org {OrgId}", request.OrgId);
            return;
        }

        var orgId = request.OrgId;
        string countryCode = request.CountryCode;
        var now = DateTimeOffset.UtcNow;

        // ---- Master lookups (code-keyed, legacy rows upgraded by name) ----
        var modeRows = await db.Set<StudyModeType>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        var modeByCode = ByCode(modeRows, e => e.Code);
        var levelRows = await db.Set<StudyLevelType>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        var levelByCode = ByCode(levelRows, e => e.Code);
        var programRows = await db.Set<StudyProgramType>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        var programByCode = ByCode(programRows, e => e.Code);
        var streamRows = await db.Set<StudyStreamType>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        var streamByCode = ByCode(streamRows, e => e.Code);
        var degreeRows = await db.Set<StudyDegreeType>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        var degreeByCode = ByCode(degreeRows, e => e.Code);
        var boardRows = await db.Set<StudyBoardType>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        var boardByCode = ByCode(boardRows, e => e.Code);
        var reservationRows = await db.Set<UserReservationCategoryType>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        var reservationByCode = ByCode(reservationRows, e => e.Code);
        var feeTypeRows = await db.Set<FeeType>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        var feeTypeByCode = ByCode(feeTypeRows, e => e.Code);

        StudyModeType? RegularMode() => ByCodeOrNull(modeByCode, "MODE-REG");

        // ---- Sessions ----
        var sessionRows = await db.Set<OrgSession>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        var sessionByCode = new Dictionary<string, OrgSession>(StringComparer.OrdinalIgnoreCase);
        foreach (var def in EduDemoCatalog.OrgSessions)
        {
            var session = EnsureSeedEntity(sessionRows, def.Code, def.Name,
                e => e.Code, e => e.Name, (e, c) => e.Code = c,
                () => new OrgSession { Name = def.Name, StartDate = def.StartDate, EndDate = def.EndDate });
            session.StartDate = def.StartDate;
            session.EndDate = def.EndDate;
            sessionByCode[def.Code] = session;
        }
        await db.SaveChangesAsync(ct);

        // ---- Batches ----
        var batchRows = await db.Set<OrgBatch>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        var batchByCode = new Dictionary<string, OrgBatch>(StringComparer.OrdinalIgnoreCase);
        foreach (var def in EduDemoCatalog.OrgBatches)
        {
            var session = ByCodeOrNull(sessionByCode, def.SessionCode);
            var mode = ByCodeOrNull(modeByCode, def.StudyModeCode);
            if (session is null || mode is null) continue;

            var batch = EnsureSeedEntity(batchRows, def.Code, def.Name,
                e => e.Code, e => e.Name, (e, c) => e.Code = c,
                () => new OrgBatch { Name = def.Name, StartDate = def.StartDate, IsDemo = def.IsDemo });
            batch.OrgSessionId = session.Id;
            batch.StudyModeTypeId = mode.Id;
            batch.IsDemo = def.IsDemo;
            batchByCode[def.Code] = batch;
        }
        await db.SaveChangesAsync(ct);

        // ---- Classes & sections ----
        var classRows = await db.Set<OrgClass>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        var classByCode = new Dictionary<string, OrgClass>(StringComparer.OrdinalIgnoreCase);
        foreach (var def in EduDemoCatalog.OrgClasses)
        {
            var mode = RegularMode();
            if (mode is null) continue;

            var cls = EnsureSeedEntity(classRows, def.Code, def.Name,
                e => e.Code, e => e.Name, (e, c) => e.Code = c,
                () => new OrgClass { Name = def.Name, StudyModeTypeId = mode.Id, IsDemo = def.IsDemo });
            cls.StudyModeTypeId = mode.Id;
            cls.IsDemo = def.IsDemo;
            classByCode[def.Code] = cls;
        }
        await db.SaveChangesAsync(ct);

        var sectionRows = await db.Set<OrgClassSection>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        var sectionByCode = new Dictionary<string, OrgClassSection>(StringComparer.OrdinalIgnoreCase);
        foreach (var def in EduDemoCatalog.OrgClassSections)
        {
            if (!classByCode.TryGetValue(def.ClassCode, out var cls)) continue;

            var section = EnsureSeedEntity(sectionRows, def.Code, def.Name,
                e => e.Code, e => e.Name, (e, c) => e.Code = c,
                () => new OrgClassSection { Name = def.Name, OrgClassId = cls.Id, IsDemo = def.IsDemo });
            section.OrgClassId = cls.Id;
            section.IsDemo = def.IsDemo;
            sectionByCode[def.Code] = section;
        }
        await db.SaveChangesAsync(ct);

        // ---- Courses ----
        var courseRows = await db.Set<Course>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        var courseByCode = new Dictionary<string, Course>(StringComparer.OrdinalIgnoreCase);
        foreach (var def in EduDemoCatalog.Courses)
        {
            if (!levelByCode.TryGetValue(def.LevelCode, out var level) ||
                !programByCode.TryGetValue(def.ProgramCode, out var program) ||
                !streamByCode.TryGetValue(def.StreamCode, out var stream) ||
                !degreeByCode.TryGetValue(def.DegreeCode, out var degree))
                continue;

            var course = EnsureSeedEntity(courseRows, def.Code, def.Name,
                e => e.CourseCode, e => e.Name, (e, c) => e.CourseCode = c,
                () => new Course
                {
                    Name = def.Name,
                    StudyLevelId = level.Id,
                    StudyProgramId = program.Id,
                    StudyStreamId = stream.Id,
                    StudyDegreeId = degree.Id,
                    Eligibility = def.Eligibility,
                    Division = def.Division,
                    DurationType = def.DurationType,
                    DurationTerm = def.DurationTerm,
                    Duration = def.Duration,
                    IsDemo = def.IsDemo
                });
            course.StudyLevelId = level.Id;
            course.StudyProgramId = program.Id;
            course.StudyStreamId = stream.Id;
            course.StudyDegreeId = degree.Id;
            course.IsDemo = def.IsDemo;
            courseByCode[def.Code] = course;
        }
        await db.SaveChangesAsync(ct);

        // ---- Course sections & subjects ----
        var courseSectionRows = await db.Set<CourseSection>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        var courseSectionByCode = new Dictionary<string, CourseSection>(StringComparer.OrdinalIgnoreCase);
        foreach (var def in EduDemoCatalog.CourseSections)
        {
            if (!courseByCode.TryGetValue(def.CourseCode, out var course)) continue;

            var section = EnsureSeedEntity(courseSectionRows, def.Code, def.Name,
                e => e.Code, e => e.Name, (e, c) => e.Code = c,
                () => new CourseSection { Name = def.Name, Code = def.Code, CourseId = course.Id, IsDemo = def.IsDemo });
            section.CourseId = course.Id;
            section.IsDemo = def.IsDemo;
            courseSectionByCode[def.Code] = section;
        }
        await db.SaveChangesAsync(ct);

        var subjectRows = await db.Set<Subject>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        foreach (var def in EduDemoCatalog.Subjects)
        {
            if (!courseByCode.TryGetValue(def.CourseCode, out var course) ||
                !courseSectionByCode.TryGetValue(def.CourseSectionCode, out var section))
                continue;

            EnsureSeedEntity(subjectRows, def.Code, def.Name,
                e => e.Code, e => e.Name, (e, c) => e.Code = c,
                () => new Subject { Name = def.Name, Code = def.Code, CourseId = course.Id, CourseSectionId = section.Id, IsDemo = def.IsDemo });
        }
        await db.SaveChangesAsync(ct);

        // ---- Fee plans ----
        var feePlanRows = await db.Set<FeePlan>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        var feePlanByCode = new Dictionary<string, FeePlan>(StringComparer.OrdinalIgnoreCase);
        foreach (var def in EduDemoCatalog.FeePlans)
        {
            if (!sessionByCode.TryGetValue(def.SessionCode, out var session) ||
                !levelByCode.TryGetValue(def.LevelCode, out var level) ||
                !courseByCode.TryGetValue(def.CourseCode, out var course))
                continue;

            var mode = RegularMode();
            if (mode is null) continue;

            var plan = EnsureSeedEntity(feePlanRows, def.Code, def.Name,
                e => e.Code, e => e.Name, (e, c) => e.Code = c,
                () => new FeePlan { Name = def.Name, IsDemo = def.IsDemo });
            plan.OrgSessionId = session.Id;
            plan.StudyModeTypeId = mode.Id;
            plan.LevelTypeId = level.Id;
            plan.CourseId = course.Id;
            plan.CourseSectionId = null;
            plan.IsDemo = def.IsDemo;
            feePlanByCode[def.Code] = plan;
        }
        await db.SaveChangesAsync(ct);

        // ---- Fee structures + schedules ----
        var feeStructureRows = await db.Set<FeeStructure>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        var feeStructureByKey = feeStructureRows
            .Where(f => f.FeePlanId > 0)
            .ToDictionary(f => (f.FeePlanId, f.FeeTypeId), f => f);

        var planStructures = new Dictionary<int, List<FeeStructure>>();
        foreach (var line in EduDemoCatalog.FeePlanLines)
        {
            if (!feePlanByCode.TryGetValue(line.PlanCode, out var plan) ||
                !feeTypeByCode.TryGetValue(line.FeeTypeCode, out var feeType))
                continue;

            var key = (plan.Id, feeType.Id);
            if (!feeStructureByKey.TryGetValue(key, out var structure))
            {
                structure = new FeeStructure
                {
                    FeePlanId = plan.Id,
                    FeeTypeId = feeType.Id,
                    Amount = line.Amount,
                    TaxAmount = feeType.TaxAmount,
                    SortOrder = line.SortOrder,
                    DepositDurationType = feeType.DepositDurationType,
                    DefaultDay = feeType.DefaultDay,
                    DefaultMonth = feeType.DefaultMonth,
                    FrequencyType = feeType.FrequencyType,
                    IsDemo = true
                };
                db.Set<FeeStructure>().Add(structure);
                feeStructureRows.Add(structure);
                feeStructureByKey[key] = structure;
            }

            if (!planStructures.TryGetValue(plan.Id, out var list))
                planStructures[plan.Id] = list = [];
            list.Add(structure);
        }
        await db.SaveChangesAsync(ct);

        // Schedules: monthly fee types get 12 installments, others a single upfront entry.
        var sessionStart = sessionByCode.Values.Select(s => s.StartDate).DefaultIfEmpty(new DateOnly(2026, 4, 1)).Min();
        var existingScheduleKeys = (await db.Set<FeeStructureSchedule>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct))
            .Select(s => (s.FeeStructureId, s.SchDate))
            .ToHashSet();

        foreach (var line in EduDemoCatalog.FeePlanLines)
        {
            if (!feePlanByCode.TryGetValue(line.PlanCode, out var plan) ||
                !feeTypeByCode.TryGetValue(line.FeeTypeCode, out var feeType) ||
                !feeStructureByKey.TryGetValue((plan.Id, feeType.Id), out var structure))
                continue;

            var isMonthly = feeType.FrequencyType == FeeFrequencyTypeEnum.Monthly;
            var months = isMonthly ? 12 : 1;
            var perInstallment = line.Amount / months;

            for (var i = 0; i < months; i++)
            {
                var schDate = isMonthly
                    ? new DateOnly(sessionStart.Year + (sessionStart.Month + i - 1) / 12, (sessionStart.Month + i - 1) % 12 + 1, 5)
                    : sessionStart;

                if (!existingScheduleKeys.Add((structure.Id, schDate))) continue;

                db.Set<FeeStructureSchedule>().Add(new FeeStructureSchedule
                {
                    FeePlanId = plan.Id,
                    FeeStructureId = structure.Id,
                    Amount = perInstallment,
                    TaxAmount = feeType.TaxAmount / months,
                    SchDate = schDate
                });
            }
        }
        await db.SaveChangesAsync(ct);

        // ---- Penalty type + rule ----
        var penaltyRows = await db.Set<FeePenalityType>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        var penaltyDef = EduDemoCatalog.PenaltyTypes[0];
        var penaltyType = EnsureSeedEntity(penaltyRows, penaltyDef.Code, penaltyDef.Name,
            e => e.Code, e => e.Name, (e, c) => e.Code = c,
            () => new FeePenalityType { Name = penaltyDef.Name });
        await db.SaveChangesAsync(ct);

        if (!await db.Set<FeePenalityTypeRule>().AnyAsync(r => r.OrgUnitId == orgId && r.PenalityTypeId == penaltyType.Id, ct))
        {
            db.Set<FeePenalityTypeRule>().Add(new FeePenalityTypeRule
            {
                PenalityTypeId = penaltyType.Id,
                FromDay = 1,
                ToDay = 10,
                Value = 50,
                PenaltyFrequency = PenaltyFrequencyEnum.Daily,
                CalculationType = CalculationTypeEnum.Fixed
            });
            await db.SaveChangesAsync(ct);
        }

        // ---- Concession types ----
        var concessionRows = await db.Set<FeeConcessionType>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        var concessionByCode = new Dictionary<string, FeeConcessionType>(StringComparer.OrdinalIgnoreCase);
        foreach (var def in EduDemoCatalog.ConcessionTypes)
        {
            if (!reservationByCode.TryGetValue(def.ReservationCategoryCode, out var category)) continue;

            var concession = EnsureSeedEntity(concessionRows, def.Code, def.Name,
                e => e.Code, e => e.Name, (e, c) => e.Code = c,
                () => new FeeConcessionType
                {
                    Name = def.Name,
                    CalculationType = def.CalculationType,
                    CalculationValue = def.CalculationValue,
                    ReservationCategoryId = category.Id
                });
            concession.ReservationCategoryId = category.Id;
            concession.CalculationType = def.CalculationType;
            concession.CalculationValue = def.CalculationValue;
            concessionByCode[def.Code] = concession;
        }
        await db.SaveChangesAsync(ct);

        // ---- Employees ----
        foreach (var emp in EduDemoCatalog.Employees)
        {
            var exists = await db.Set<OrgUser>().AnyAsync(u => u.Email == emp.Email && !string.IsNullOrEmpty(emp.Email), ct);
            if (!exists)
            {
                db.Set<OrgUser>().Add(new OrgUser
                {
                    ExternalUserRef = Guid.NewGuid(),
                    Name = emp.Name,
                    Email = emp.Email,
                    MobileNo = emp.Mobile
                });
            }
        }
        await db.SaveChangesAsync(ct);

        // ---- Students + batch enrollments ----
        var board = ByCodeOrNull(boardByCode, "BRD-CBSE");
        var generalCategory = ByCodeOrNull(reservationByCode, "RSC-GEN");

        for (var i = 0; i < EduDemoCatalog.Students.Length; i++)
        {
            var def = EduDemoCatalog.Students[i];

            var student = await db.Set<Student>().FirstOrDefaultAsync(s => s.OrgUnitId == orgId && s.RegistrationNo == def.RegNo, ct);
            if (student is null)
            {
                student = new Student
                {
                    FName = def.FName,
                    LName = def.LName,
                    DOB = def.DOB,
                    RegistrationNo = def.RegNo,
                    RegistrationDate = new DateOnly(2026, 3, 1),
                    Address = "Demo Address, Bangalore",
                    Phone = $"98765{10000 + i}",
                    Email = def.Email,
                    ReservationCategoryId = generalCategory?.Id,
                    IsDemo = true
                };
                db.Set<Student>().Add(student);
                await db.SaveChangesAsync(ct);
            }

            if (!batchByCode.TryGetValue(def.BatchCode, out var batch) ||
                !classByCode.TryGetValue(def.ClassCode, out var cls) ||
                !sectionByCode.TryGetValue(def.ClassSectionCode, out var section) ||
                !courseByCode.TryGetValue(def.CourseCode, out var course) ||
                !courseSectionByCode.TryGetValue(def.CourseSectionCode, out var courseSection) ||
                !feePlanByCode.TryGetValue(def.FeePlanCode, out var feePlan))
                continue;

            var alreadyEnrolled = await db.Set<StudentBatch>()
                .AnyAsync(sb => sb.StudentId == student.Id && sb.CourseId == course.Id, ct);
            if (alreadyEnrolled) continue;

            FeeConcessionType? concession = null;
            if (!string.IsNullOrEmpty(def.ConcessionCode))
                concessionByCode.TryGetValue(def.ConcessionCode, out concession);

            var studentBatch = new StudentBatch
            {
                StudentId = student.Id,
                ApplicationFormNo = $"AF-{def.RegNo}",
                RollNo = $"ROL-{def.RegNo}",
                EnrollmentDate = new DateOnly(2026, 4, 1),
                OrgClassId = cls.Id,
                ClassSectionId = section.Id,
                CourseId = course.Id,
                CourseSectionId = courseSection.Id,
                OrgBatchId = batch.Id,
                LastExamName = "Class X Board Examination",
                LastExamBoard = board?.ShortName ?? "CBSE",
                FeePlanId = feePlan.Id,
                FeeConcessionTypeId = concession?.Id,
                FeeConcessionRemark = concession is not null ? "Concession applied" : string.Empty,
                IsDemo = true
            };
            db.Set<StudentBatch>().Add(studentBatch);
            await db.SaveChangesAsync(ct);
        }

        // ---- Fee challans, details & receipts (idempotent: batches that already
        // have a challan are skipped, so re-seeding tops up missing billing only) ----
        var dueDate = sessionByCode.TryGetValue("SES-2026-27", out var primarySession)
            ? primarySession.StartDate.AddDays(45)
            : new DateOnly(2026, 5, 16);

        var demoBatches = await db.Set<StudentBatch>()
            .Where(sb => sb.OrgUnitId == orgId && sb.IsDemo == true)
            .OrderBy(sb => sb.RollNo)
            .ToListAsync(ct);
        var billedBatchIds = (await db.Set<FeeChallan>()
                .Where(c => c.OrgUnitId == orgId)
                .Select(c => c.StudentBatchId)
                .ToListAsync(ct))
            .ToHashSet();
        var concessionById = concessionRows
            .Where(c => c.Id > 0)
            .ToDictionary(c => c.Id);

        var challanIndex = 0;
        var challansCreated = 0;
        foreach (var studentBatch in demoBatches)
        {
            if (billedBatchIds.Contains(studentBatch.Id)) continue;

            var structures = planStructures.TryGetValue(studentBatch.FeePlanId, out var list)
                ? list
                : new List<FeeStructure>();
            if (structures.Count == 0) continue;

            concessionById.TryGetValue(studentBatch.FeeConcessionTypeId ?? 0, out var concession);

            var challan = new FeeChallan
            {
                ChallanNo = $"CHN-2026-{++challanIndex:D4}",
                StudentBatchId = studentBatch.Id,
                DueDate = dueDate,
                TotalFee = structures.Sum(s => s.Amount + s.TaxAmount)
            };
            db.Set<FeeChallan>().Add(challan);
            await db.SaveChangesAsync(ct);
            challansCreated++;

            foreach (var structure in structures)
            {
                var concessionAmount = concession is { CalculationType: CalculationTypeEnum.Percentage }
                    ? structure.Amount * (decimal)(concession.CalculationValue / 100.0)
                    : 0m;

                db.Set<FeeChallanDetail>().Add(new FeeChallanDetail
                {
                    ChallanId = challan.Id,
                    FeeStructureId = structure.Id,
                    Amount = structure.Amount,
                    TaxAmount = structure.TaxAmount,
                    Concession = concessionAmount,
                    Paid = 0m,
                    SchDate = dueDate
                });
            }
            await db.SaveChangesAsync(ct);

            // First 5 students fully paid, next 5 partially paid — leaves a visible paid/due mix.
            decimal? paid = challanIndex <= 5 ? challan.TotalFee : challanIndex <= 10 ? challan.TotalFee * 0.5m : (decimal?)null;
            if (paid is not null)
            {
                db.Set<FeeChallanReceipt>().Add(new FeeChallanReceipt
                {
                    FeeChallanId = challan.Id,
                    DueAmount = challan.TotalFee,
                    Paid = paid,
                    PaidAt = now.AddDays(-10 + challanIndex)
                });
                await db.SaveChangesAsync(ct);
            }
        }

        logger.LogInformation(
            "Seeded demo data for org {OrgId} (country {CountryCode}): {Sessions} sessions, {Batches} batches, {Classes} classes, {Sections} sections, {Courses} courses, {Subjects} subjects, {Plans} fee plans, {Students} students, {Employees} employees, {Challans} challans",
            orgId, countryCode,
            EduDemoCatalog.OrgSessions.Length, EduDemoCatalog.OrgBatches.Length,
            EduDemoCatalog.OrgClasses.Length, EduDemoCatalog.OrgClassSections.Length,
            EduDemoCatalog.Courses.Length, EduDemoCatalog.Subjects.Length,
            EduDemoCatalog.FeePlans.Length, EduDemoCatalog.Students.Length,
            EduDemoCatalog.Employees.Length, challansCreated);
    }
}
