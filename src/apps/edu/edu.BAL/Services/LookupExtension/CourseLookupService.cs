using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Edu.CoreEntities;

namespace Edu.BAL.Services;

public partial class LookupService
{
    public async Task<Dictionary<string, object>> GetCourseMasterLookup(string version, CancellationToken ct = default)
    {
        return await GetCachedDictionaryAsync("course-master", async ct =>
        {
            var _entities = new
            {
                duration = new[] { "FullTime", "PartTime", "Distance" },
                qualification = new[] { "HigherSecondary", "Graduate", "PostGraduate", "Doctorate" },
                durationTerms = new[] { "Semester", "Year", "Month", "Trimester" },
                divisionType = new[] { "First", "Second", "Third", "Pass" }
            };

            var dItem = new Dictionary<string, object>();
            dItem.Add("studyDegree", await StudyDegreeTypeLookupInfo());
            dItem.Add("studyMode", await StudyModeTypeLookupInfo());
            dItem.Add("studyLevel", await StudyLevelTypeLookupInfo());
            dItem.Add("studyStream", await StudyStreamTypeLookupInfo());
            dItem.Add("staticMasterType", _entities);
            return dItem;
        }, ct);
    }

    public async Task<Dictionary<string, object>> GetClassMasterLookup(string version, CancellationToken ct = default)
    {
        return await GetCachedDictionaryAsync("class-master", async ct =>
        {
            var dItem = new Dictionary<string, object>();
            dItem.Add("studyMode", await StudyModeTypeLookupInfo());
            dItem.Add("studyLevel", await StudyLevelTypeLookupInfo());
            dItem.Add("classes", await OrgClassLookupInfo());
            dItem.Add("sections", await OrgClassSectionLookupInfo());
            return dItem;
        }, ct);
    }

    public async Task<Dictionary<string, object>> GetStudentLookup(string version, CancellationToken ct = default)
    {
        return await GetCachedDictionaryAsync("student", async ct =>
        {
            var dItem = new Dictionary<string, object>();
            dItem.Add("reservationCategory", await UserReservationCategoryTypeLookupInfo());
            dItem.Add("batch", await OrgBatchLookupInfo());
            dItem.Add("orgSession", await OrgSessionLookupInfo());
            dItem.Add("classes", await OrgClassLookupInfo());
            dItem.Add("course", await CourseLookupInfo(c => c.IsActive != false));
            dItem.Add("feeConcession", await FeeConcessionTypeLookupInfo());
            dItem.Add("feePenaltyTypes", await FeePenalityTypeLookupInfo());
            return dItem;
        }, ct);
    }
}
