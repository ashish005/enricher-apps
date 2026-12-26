using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Edu.CoreEntities;

namespace Edu.BAL.Services;

public partial class LookupService
{
    public async Task<Dictionary<string, object>> GetFeePlanLookup(string version, CancellationToken ct = default)
    {
        return await GetCachedDictionaryAsync("fee-plan", async ct =>
        {
            var dItem = new Dictionary<string, object>();
            dItem.Add("studyMode", await StudyModeTypeLookupInfo());
            dItem.Add("studyLevel", await StudyLevelTypeLookupInfo());
            dItem.Add("feeTypes", await FeeTypeLookupInfo());
            dItem.Add("reservationCategory", await UserReservationCategoryTypeLookupInfo());
            dItem.Add("batch", await OrgBatchLookupInfo());
            dItem.Add("feeConcession", await FeeConcessionTypeLookupInfo());
            dItem.Add("feePenaltyTypes", await FeePenalityTypeLookupInfo());
            dItem.Add("courses", await CourseLookupInfo(c => c.IsActive != false));
            dItem.Add("orgSession", await OrgSessionLookupInfo());
            return dItem;
        }, ct);
    }

    public async Task<Dictionary<string, object>> GetFeeMasterLookup(string version, CancellationToken ct = default)
    {
        return await GetCachedDictionaryAsync("fee-master", async ct =>
        {
            var dItem = new Dictionary<string, object>();
            dItem.Add("course", await CourseLookupInfo(c => c.IsActive != false));
            dItem.Add("studyMode", await StudyModeTypeLookupInfo());
            dItem.Add("orgSession", await OrgSessionLookupInfo());
            dItem.Add("feeTypes", await FeeTypeLookupInfo());
            dItem.Add("classes", await OrgClassLookupInfo());
            dItem.Add("feePenaltyTypes", await FeePenalityTypeLookupInfo());
            return dItem;
        }, ct);
    }

    public async Task<Dictionary<string, object>> GetFeeLookup(string version, CancellationToken ct = default)
    {
        return await GetCachedDictionaryAsync("fee", async ct =>
        {
            var dItem = new Dictionary<string, object>();
            dItem.Add("studyMode", await StudyModeTypeLookupInfo());
            dItem.Add("studyLevel", await StudyLevelTypeLookupInfo());
            dItem.Add("reservationCategory", await UserReservationCategoryTypeLookupInfo());
            dItem.Add("batch", await OrgBatchLookupInfo());
            dItem.Add("feeConcession", await FeeConcessionTypeLookupInfo());
            dItem.Add("feePenaltyTypes", await FeePenalityTypeLookupInfo());
            return dItem;
        }, ct);
    }

    public async Task<Dictionary<string, object>> GetOrgBatchLookup(int orgBatchId, CancellationToken ct = default)
    {
        return await GetCachedDictionaryAsync($"org-batch-{orgBatchId}", async ct =>
        {
            var batch = await Db.Set<OrgBatch>().AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == orgBatchId, ct);
            if (batch is null) return new Dictionary<string, object>();

            var dItem = new Dictionary<string, object>();
            if (batch.StudyModeTypeId is { } modeId && modeId > 0)
            {
                dItem.Add("courses", await CourseLookupInfo(c => c.IsActive != false && c.StudyStreamId == 0));
                dItem.Add("classes", await OrgClassLookupInfo());
            }
            else
            {
                dItem.Add("courses", await CourseLookupInfo(c => c.IsActive != false));
                dItem.Add("classes", await OrgClassLookupInfo());
            }
            return dItem;
        }, ct);
    }

    public async Task<Dictionary<string, object>> GetBatchSesssionLookup(string version, CancellationToken ct = default)
    {
        return await GetCachedDictionaryAsync("batch-session", async ct =>
        {
            var dItem = new Dictionary<string, object>();
            dItem.Add("orgSession", await OrgSessionLookupInfo());
            dItem.Add("batch", await OrgBatchLookupInfo());
            return dItem;
        }, ct);
    }
}
