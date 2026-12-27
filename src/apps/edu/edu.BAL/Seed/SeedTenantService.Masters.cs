using Edu.BAL.Seed.Catalogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using IMS.Enums;
using Shared.Core;
using Edu.CoreEntities;
using System;
using System.Linq;

namespace Edu.BAL.Services;

public sealed partial class SeedTenantService
{
    private static readonly Guid SystemUserId = Guid.Parse("00000000-0000-0000-0000-000000000001");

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

            var categoryEntity = new UserReservationCategoryType { Name = def.Name };
            db.Set<UserReservationCategoryType>().Add(categoryEntity);
            reservationsByName[def.Name] = categoryEntity;
        }

        await db.SaveChangesAsync(ct);
        logger.LogInformation("Seeded global edu masters for org {OrgId}", orgId);
    }

    public async Task SeedCountryMastersAsync(SeedTenantReq request, CancellationToken ct = default)
    {
        var orgId = request.OrgId;
        string countryCode = request.CountryCode;

        var levels = await db.Set<StudyLevelType>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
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
                Name = def.Name,
                MasterType = "StudyLevel",
                SortOrder = def.SortOrder
            };
            db.Set<StudyLevelType>().Add(levelEntity);
            levelsByName[def.Name] = levelEntity;
        }

        await db.SaveChangesAsync(ct);

        var programs = await db.Set<StudyProgramType>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        var programsByKey = programs.ToDictionary(x => (x.StudyLevelId, x.Name), x => x);

        foreach (var def in EduMasterCatalog.CountryStudyPrograms.Where(p => p.CountryCode == countryCode))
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
                Name = def.Name,
                StudyLevelId = level.Id
            };
            db.Set<StudyProgramType>().Add(programEntity);
            programsByKey[key] = programEntity;
        }

        var streams = await db.Set<StudyStreamType>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        var streamsByName = streams.ToDictionary(x => x.Name, x => x, StringComparer.OrdinalIgnoreCase);

        foreach (var def in EduMasterCatalog.StudyStreams)
        {
            if (streamsByName.TryGetValue(def.Name, out var stream))
            {
                continue;
            }

            var streamEntity = new StudyStreamType
            {
                Name = def.Name,
                MasterType = "StudyStream"
            };
            db.Set<StudyStreamType>().Add(streamEntity);
            streamsByName[def.Name] = streamEntity;
        }

        var degrees = await db.Set<StudyDegreeType>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        var degreesByName = degrees.ToDictionary(x => x.Name, x => x, StringComparer.OrdinalIgnoreCase);

        foreach (var def in EduMasterCatalog.StudyDegrees)
        {
            if (degreesByName.TryGetValue(def.Name, out var degree))
            {
                continue;
            }

            var degreeEntity = new StudyDegreeType
            {
                Name = def.Name,
                MasterType = "StudyDegree"
            };
            db.Set<StudyDegreeType>().Add(degreeEntity);
            degreesByName[def.Name] = degreeEntity;
        }

        var boards = await db.Set<StudyBoardType>().Where(x => x.OrgUnitId == orgId).ToListAsync(ct);
        var boardsByShortName = boards.ToDictionary(x => x.ShortName, x => x, StringComparer.OrdinalIgnoreCase);

        foreach (var def in EduMasterCatalog.StudyBoards.Where(b => b.CountryCode == countryCode))
        {
            if (boardsByShortName.TryGetValue(def.ShortName, out var board))
            {
                continue;
            }

            var boardEntity = new StudyBoardType
            {
                Name = def.Name,
                ShortName = def.ShortName,
                IsJuniorBoard = def.IsJuniorBoard,
                IsSeniorBoard = def.IsSeniorBoard,
                IsGraduateBoard = false
            };
            db.Set<StudyBoardType>().Add(boardEntity);
            boardsByShortName[def.ShortName] = boardEntity;
        }

        await SeedFeeTypesAsync(request, ct);

        await db.SaveChangesAsync(ct);
        logger.LogInformation("Seeded country edu masters for org {OrgId} (country {CountryCode})", orgId, countryCode);
    }

    public async Task SeedFeeTypesAsync(SeedTenantReq request, CancellationToken ct = default)
    {
        var orgId = request.OrgId;

        var existing = await db.Set<FeeType>()
            .Where(x => x.OrgUnitId == orgId)
            .ToListAsync(ct);
        var existingByName = existing.ToDictionary(x => x.Name, x => x, StringComparer.OrdinalIgnoreCase);

        foreach (var def in EduMasterCatalog.FeeTypes)
        {
            if (existingByName.TryGetValue(def.Name, out var feeType))
            {
                continue;
            }

            var entity = new FeeType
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
            };
            db.Set<FeeType>().Add(entity);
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
        var branchId = request.OrgBranchId;
        string countryCode = request.CountryCode;
        var now = DateTimeOffset.UtcNow;

        // ---- Session / batch / class / section / course (already partially seeded) ----
        var existingSession = await db.Set<OrgSession>().FirstOrDefaultAsync(s => s.OrgUnitId == orgId && s.Name == "2026-27", ct);
        if (existingSession is null)
        {
            existingSession = new OrgSession
            {
                Name = "2026-27",
                StartDate = new DateOnly(2026, 4, 1),
                EndDate = new DateOnly(2027, 3, 31)
            };
            db.Set<OrgSession>().Add(existingSession);
            await db.SaveChangesAsync(ct);
        }

        var existingBatch = await db.Set<OrgBatch>().FirstOrDefaultAsync(b => b.OrgUnitId == orgId && b.Name == "Grade 10 - 2026-27", ct);
        if (existingBatch is null)
        {
            existingBatch = new OrgBatch
            {
                Name = "Grade 10 - 2026-27",
                StartDate = new DateOnly(2026, 4, 1),
                OrgSessionId = existingSession.Id,
                StudyModeTypeId = await GetStudyModeTypeId(orgId, "Regular", ct),
                IsDemo = true
            };
            db.Set<OrgBatch>().Add(existingBatch);
            await db.SaveChangesAsync(ct);
        }

        var existingClass = await db.Set<OrgClass>().FirstOrDefaultAsync(c => c.OrgUnitId == orgId && c.Name == "Section A", ct);
        if (existingClass is null)
        {
            existingClass = new OrgClass
            {
                Name = "Section A",
                StudyModeTypeId = await GetStudyModeTypeId(orgId, "Regular", ct),
                IsDemo = true
            };
            db.Set<OrgClass>().Add(existingClass);
            await db.SaveChangesAsync(ct);
        }

        var existingSection = await db.Set<OrgClassSection>().FirstOrDefaultAsync(s => s.OrgUnitId == orgId && s.Name == "A-1", ct);
        if (existingSection is null)
        {
            existingSection = new OrgClassSection
            {
                OrgClassId = existingClass.Id,
                Name = "A-1",
                IsDemo = true
            };
            db.Set<OrgClassSection>().Add(existingSection);
            await db.SaveChangesAsync(ct);
        }

        var level = await db.Set<StudyLevelType>().FirstOrDefaultAsync(l => l.OrgUnitId == orgId && l.Name == "Secondary", ct);
        var program = level is not null
            ? await db.Set<StudyProgramType>().FirstOrDefaultAsync(p => p.OrgUnitId == orgId && p.StudyLevelId == level.Id && p.Name == "High School", ct)
            : null;
        var stream = await db.Set<StudyStreamType>().FirstOrDefaultAsync(s => s.OrgUnitId == orgId && s.Name == "Science", ct);
        var degree = await db.Set<StudyDegreeType>().FirstOrDefaultAsync(d => d.OrgUnitId == orgId && d.Name == "B.Sc.", ct);

        Course? existingCourse = null;
        if (level is not null && program is not null && stream is not null && degree is not null)
        {
            existingCourse = await db.Set<Course>().FirstOrDefaultAsync(c => c.OrgUnitId == orgId && c.Name == "Grade 10 Science", ct);
            if (existingCourse is null)
            {
                existingCourse = new Course
                {
                    Name = "Grade 10 Science",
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
                };
                db.Set<Course>().Add(existingCourse);
                await db.SaveChangesAsync(ct);
            }
        }

        var courseSection = existingCourse is not null
            ? await db.Set<CourseSection>().FirstOrDefaultAsync(cs => cs.OrgUnitId == orgId && cs.CourseId == existingCourse.Id && cs.Name == "A", ct)
            : null;
        if (courseSection is null && existingCourse is not null)
        {
            courseSection = new CourseSection
            {
                CourseId = existingCourse.Id,
                Name = "A",
                Code = "G10-A",
                IsDemo = true
            };
            db.Set<CourseSection>().Add(courseSection);
            await db.SaveChangesAsync(ct);
        }

        // ---- Penalty type + rules ----
        var penaltyType = await db.Set<FeePenalityType>().FirstOrDefaultAsync(p => p.OrgUnitId == orgId && p.Name == "Late Payment Penalty", ct);
        if (penaltyType is null)
        {
            penaltyType = new FeePenalityType
            {
                Name = "Late Payment Penalty"
            };
            db.Set<FeePenalityType>().Add(penaltyType);
            await db.SaveChangesAsync(ct);
        }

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

        // ---- Concession type ----
        var generalCategory = await db.Set<UserReservationCategoryType>().FirstOrDefaultAsync(c => c.OrgUnitId == orgId && c.Name == "General", ct);
        var concessionType = await db.Set<FeeConcessionType>().FirstOrDefaultAsync(c => c.OrgUnitId == orgId && c.Name == "Sibling Concession", ct);
        if (concessionType is null && generalCategory is not null)
        {
            concessionType = new FeeConcessionType
            {
                Name = "Sibling Concession",
                CalculationType = CalculationTypeEnum.Percentage,
                CalculationValue = 10,
                ReservationCategoryId = generalCategory.Id
            };
            db.Set<FeeConcessionType>().Add(concessionType);
            await db.SaveChangesAsync(ct);
        }

        // ---- Fee plan + structure + schedule ----
        var tuitionFee = await db.Set<FeeType>().FirstOrDefaultAsync(f => f.OrgUnitId == orgId && f.Name == "Tuition Fee", ct);
        var studyMode = await db.Set<StudyModeType>().FirstOrDefaultAsync(m => m.OrgUnitId == orgId && m.Name == "Regular", ct);

        FeePlan? feePlan = null;
        if (existingCourse is not null && tuitionFee is not null && studyMode is not null && level is not null)
        {
            feePlan = await db.Set<FeePlan>().FirstOrDefaultAsync(fp => fp.OrgUnitId == orgId && fp.Name == "Grade 10 Fee Plan 2026-27", ct);
            if (feePlan is null)
            {
                feePlan = new FeePlan
                {
                    Name = "Grade 10 Fee Plan 2026-27",
                    OrgSessionId = existingSession.Id,
                    StudyModeTypeId = studyMode.Id,
                    LevelTypeId = level.Id,
                    CourseId = existingCourse.Id,
                    IsDemo = true
                };
                db.Set<FeePlan>().Add(feePlan);
                await db.SaveChangesAsync(ct);
            }

            if (!await db.Set<FeeStructure>().AnyAsync(fs => fs.OrgUnitId == orgId && fs.FeePlanId == feePlan.Id && fs.FeeTypeId == tuitionFee.Id, ct))
            {
                var feeStructure = new FeeStructure
                {
                    FeePlanId = feePlan.Id,
                    FeeTypeId = tuitionFee.Id,
                    Amount = 50000m,
                    TaxAmount = 0m,
                    SortOrder = 1,
                    DepositDurationType = DepositDurationTypeEnum.Monthly,
                    DefaultDay = null,
                    DefaultMonth = null,
                    FrequencyType = FeeFrequencyTypeEnum.Monthly,
                    IsDemo = true
                };
                db.Set<FeeStructure>().Add(feeStructure);
                await db.SaveChangesAsync(ct);

                var monthlyAmount = 50000m / 12m;
                var scheduleMonths = new[] { 4, 5, 6, 7, 8, 9, 10, 11, 12, 1, 2, 3 };
                foreach (var month in scheduleMonths)
                {
                    var schDate = new DateOnly(month >= 4 ? 2026 : 2027, month, 5);
                    db.Set<FeeStructureSchedule>().Add(new FeeStructureSchedule
                    {
                        FeePlanId = feePlan.Id,
                        FeeStructureId = feeStructure.Id,
                        Amount = monthlyAmount,
                        TaxAmount = 0m,
                        SchDate = schDate
                    });
                }
                await db.SaveChangesAsync(ct);
            }
        }

        // ---- Employees (OrgUsers) ----
        var employeeNames = new[]
        {
            ("Rajesh Sharma", "rajesh.sharma@edudemo.in", "9876543201"),
            ("Priya Iyer", "priya.iyer@edudemo.in", "9876543202"),
            ("Amit Patel", "amit.patel@edudemo.in", "9876543203"),
            ("Sneha Rao", "sneha.rao@edudemo.in", "9876543204"),
            ("Vikram Singh", "vikram.singh@edudemo.in", "9876543205"),
        };
        foreach (var (name, email, mobile) in employeeNames)
        {
            var exists = await db.Set<OrgUser>().AnyAsync(u => u.Email == email && !string.IsNullOrEmpty(email), ct);
            if (exists) continue;
            db.Set<OrgUser>().Add(new OrgUser
            {
                ExternalUserRef = Guid.NewGuid(),
                Name = name,
                Email = email,
                MobileNo = mobile
            });
        }
        await db.SaveChangesAsync(ct);

        // ---- Students + StudentBatches ----
        var studentNames = new[]
        {
            ("Arjun", "Mehta", "arjun.mehta@edudemo.in", "STU1001"),
            ("Kavya", "Nair", "kavya.nair@edudemo.in", "STU1002"),
            ("Rohan", "Das", "rohan.das@edudemo.in", "STU1003"),
            ("Ananya", "Das", "ananya.das@edudemo.in", "STU1004"),
            ("Siddharth", "Rao", "siddharth.rao@edudemo.in", "STU1005"),
        };

        foreach (var (fname, lname, email, regNo) in studentNames)
        {
            var exists = await db.Set<Student>().AnyAsync(s => s.OrgUnitId == orgId && s.RegistrationNo == regNo, ct);
            if (exists) continue;

            var student = new Student
            {
                FName = fname,
                LName = lname,
                DOB = new DateOnly(2010, 6, 15),
                RegistrationNo = regNo,
                RegistrationDate = new DateOnly(2026, 3, 1),
                Address = "Demo Address, Bangalore",
                Phone = $"9876543{regNo.Substring(3)}",
                Email = email,
                IsDemo = true
            };
            db.Set<Student>().Add(student);
            await db.SaveChangesAsync(ct);

            if (existingBatch is not null && existingClass is not null && existingSection is not null && existingCourse is not null && courseSection is not null && feePlan != null)
            {
                var concessionId = concessionType?.Id;
                db.Set<StudentBatch>().Add(new StudentBatch
                {
                    StudentId = student.Id,
                    ApplicationFormNo = $"AF{regNo.Substring(3)}",
                    RollNo = regNo,
                    EnrollmentDate = new DateOnly(2026, 4, 1),
                    OrgClassId = existingClass.Id,
                    ClassSectionId = existingSection.Id,
                    CourseId = existingCourse.Id,
                    CourseSectionId = courseSection.Id,
                    OrgBatchId = existingBatch.Id,
                    FeePlanId = feePlan.Id,
                    FeeConcessionTypeId = concessionId,
                    FeeConcessionRemark = concessionId is not null ? "Sibling discount applied" : string.Empty,
                    IsDemo = true
                });
                await db.SaveChangesAsync(ct);
            }
        }

        logger.LogInformation("Seeded demo data for org {OrgId} (country {countryCode}): session, batch, class, section, course, penalty type, concession type, fee plan, students, employees",
            orgId, countryCode);
    }

    private async Task<int> GetStudyModeTypeId(Guid orgId, string name, CancellationToken ct)
    {
        var mode = await db.Set<StudyModeType>().FirstOrDefaultAsync(m => m.OrgUnitId == orgId && m.Name == name, ct);
        return mode?.Id ?? 1;
    }
}
