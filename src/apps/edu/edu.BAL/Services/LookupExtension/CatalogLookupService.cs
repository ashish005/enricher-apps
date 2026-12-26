using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Edu.CoreEntities;

namespace Edu.BAL.Services;

public partial class LookupService
{
    public async Task<List<object>> StudyModeTypeLookupInfo() => await Db.Set<StudyModeType>().AsNoTracking()
        .Select(r => new { Id = r.Id, Name = r.Name, IsDefault = r.IsDefault, SortOrder = r.SortOrder, IsActive = r.IsActive })
        .ToListAsync<object>();

    public async Task<List<object>> StudyLevelTypeLookupInfo() => await Db.Set<StudyLevelType>().AsNoTracking()
        .Include(r => r.ProgramTypes)
        .Select(r => new
        {
            Id = r.Id,
            Name = r.Name,
            MasterType = r.MasterType,
            SortOrder = r.SortOrder,
            IsActive = r.IsActive,
            ProgramTypes = r.ProgramTypes.Select(p => new { p.Id, p.Name }).ToList<object>()
        }).ToListAsync<object>();

    public async Task<List<object>> StudyProgramTypeLookupInfo() => await Db.Set<StudyProgramType>().AsNoTracking()
        .Include(r => r.StudyLevel)
        .Select(r => new { Id = r.Id, Name = r.Name, StudyLevelId = r.StudyLevelId, StudyLevelName = r.StudyLevel.Name, IsActive = r.IsActive })
        .ToListAsync<object>();

    public async Task<List<object>> StudyStreamTypeLookupInfo() => await Db.Set<StudyStreamType>().AsNoTracking()
        .Select(r => new { Id = r.Id, Name = r.Name, MasterType = r.MasterType, IsActive = r.IsActive })
        .ToListAsync<object>();

    public async Task<List<object>> StudyDegreeTypeLookupInfo() => await Db.Set<StudyDegreeType>().AsNoTracking()
        .Select(r => new { Id = r.Id, Name = r.Name, MasterType = r.MasterType, IsActive = r.IsActive })
        .ToListAsync<object>();

    public async Task<List<object>> StudyBoardTypeLookupInfo() => await Db.Set<StudyBoardType>().AsNoTracking()
        .Select(r => new { Id = r.Id, Name = r.Name, ShortName = r.ShortName, IsJuniorBoard = r.IsJuniorBoard, IsSeniorBoard = r.IsSeniorBoard, IsGraduateBoard = r.IsGraduateBoard, IsActive = r.IsActive })
        .ToListAsync<object>();

    public async Task<List<object>> OrgSessionLookupInfo() => await Db.Set<OrgSession>().AsNoTracking()
        .Select(r => new { Id = r.Id, Name = r.Name, StartDate = r.StartDate, EndDate = r.EndDate, IsActive = r.IsActive })
        .Where(e => e.IsActive)
        .ToListAsync<object>();

    public async Task<List<object>> OrgBatchLookupInfo() => await Db.Set<OrgBatch>().AsNoTracking()
        .Select(r => new { Id = r.Id, Name = r.Name, OrgSessionId = r.OrgSessionId, StudyModeTypeId = r.StudyModeTypeId, IsActive = r.IsActive })
        .Where(e => e.IsActive)
        .ToListAsync<object>();

    public async Task<List<object>> OrgClassLookupInfo() => await Db.Set<OrgClass>().AsNoTracking()
        .Select(r => new { Id = r.Id, Name = r.Name, StudyModeTypeId = r.StudyModeTypeId, IsActive = r.IsActive })
        .Where(e => e.IsActive)
        .ToListAsync<object>();

    public async Task<List<object>> OrgClassSectionLookupInfo() => await Db.Set<OrgClassSection>().AsNoTracking()
        .Select(r => new { Id = r.Id, Name = r.Name, OrgClassId = r.OrgClassId, IsActive = r.IsActive })
        .Where(e => e.IsActive)
        .ToListAsync<object>();

    public async Task<List<object>> FeeTypeLookupInfo() => await Db.Set<FeeType>().AsNoTracking()
        .OrderBy(r => r.SortOrder ?? 0)
        .Select(r => new
        {
            Id = r.Id,
            Name = r.Name,
            Amount = r.Amount,
            TaxAmount = r.TaxAmount,
            IsRefundable = r.IsRefundable,
            SortOrder = r.SortOrder,
            DepositDurationType = r.DepositDurationType,
            DefaultDay = r.DefaultDay,
            DefaultMonth = r.DefaultMonth,
            FrequencyType = r.FrequencyType,
            IsActive = r.IsActive
        }).ToListAsync<object>();

    public async Task<List<object>> FeeConcessionTypeLookupInfo() => await Db.Set<FeeConcessionType>().AsNoTracking()
        .Select(r => new
        {
            Id = r.Id,
            Name = r.Name,
            CalculationType = r.CalculationType,
            CalculationValue = r.CalculationValue,
            Remark = r.Remark,
            ReservationCategoryId = r.ReservationCategoryId,
            IsActive = r.IsActive
        }).ToListAsync<object>();

    public async Task<List<object>> FeePenalityTypeLookupInfo() => await Db.Set<FeePenalityType>().AsNoTracking()
        .Select(r => new { Id = r.Id, Name = r.Name, IsActive = r.IsActive })
        .ToListAsync<object>();

    public async Task<List<object>> CourseLookupInfo(Expression<Func<Course, bool>> condition) => await Db.Set<Course>().AsNoTracking()
        .Include(r => r.StudyLevel)
        .Include(r => r.StudyStream)
        .Include(r => r.StudyDegree)
        .Include(r => r.StudyProgram)
        .Where(condition)
        .Select(r => new
        {
            Id = r.Id,
            Name = r.Name,
            Abbreviation = r.Abbreviation,
            CourseCode = r.CourseCode,
            StudyLevelId = r.StudyLevelId,
            StudyLevel = r.StudyLevel.Name,
            StudyProgramId = r.StudyProgramId,
            StudyProgramName = r.StudyProgram.Name,
            StudyStreamId = r.StudyStreamId,
            StudyStreamName = r.StudyStream.Name,
            StudyDegreeId = r.StudyDegreeId,
            StudyDegreeName = r.StudyDegree.Name,
            Eligibility = r.Eligibility,
            Division = r.Division,
            DurationType = r.DurationType,
            DurationTerm = r.DurationTerm,
            Duration = r.Duration,
            IsActive = r.IsActive
        }).ToListAsync<object>();

    public async Task<List<object>> UserReservationCategoryTypeLookupInfo() => await Db.Set<UserReservationCategoryType>().AsNoTracking()
        .Select(r => new { Id = r.Id, Name = r.Name, IsActive = r.IsActive })
        .ToListAsync<object>();
}
