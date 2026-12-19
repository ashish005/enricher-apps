using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;
using TMS.DomainEntities;
using TMS.DomainEntities.Rental;
using TMS.Enums;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;
public sealed partial class CatalogSeeder
{
    public async Task<Dictionary<string, TripSheetLineType>> SeedTripSheetLineTypesAsync(Guid orgId, CancellationToken ct = default)
    {
        var lineTypeDict = (await db.Set<TripSheetLineType>()
            .Where(x => x.OrgUnitId == orgId)
            .ToListAsync(ct))
            .ToDictionary(x => x.Code!, StringComparer.OrdinalIgnoreCase);

        foreach (var def in TripSheetCatalog.LineTypes)
        {
            if (lineTypeDict.TryGetValue(def.Code, out var entity))
            {
                entity.Code = def.Code;
                entity.Name = def.Name;
                continue;
            }

            entity = new TripSheetLineType { Name = def.Name, Code = def.Code };
            db.Set<TripSheetLineType>().Add(entity);
            lineTypeDict[entity.Code] = entity;
        }

        var metricUnitDict = (await db.Set<MetricUnitType>()
            .Where(x => x.OrgUnitId == orgId)
            .ToListAsync(ct))
            .ToDictionary(x => x.Name, StringComparer.OrdinalIgnoreCase);

        var lineHeadDict = (await db.Set<TripSheetLineHead>()
            .Where(x => x.OrgUnitId == orgId)
            .ToListAsync(ct))
            .ToDictionary(x => $"{x.Code}|{x.TripSheetLineTypeId}", StringComparer.OrdinalIgnoreCase);

        foreach (var def in TripSheetCatalog.LineHeads)
        {
            if (!lineTypeDict.TryGetValue(def.LineType, out var lineType))
            {
                logger.LogWarning("Line type {LineType} not found for head {HeadName}", def.LineType, def.Name);
                continue;
            }

            int? metricUnitId = null;
            if (!string.IsNullOrEmpty(def.MetricUnit) && metricUnitDict.TryGetValue(def.MetricUnit, out var mu))
            {
                metricUnitId = mu.Id;
            }

            var key = $"{def.Code}|{lineType.Id}";
            if (lineHeadDict.TryGetValue(key, out var head))
            {
                head.Code = def.Code;
                head.Name = def.Name;
                head.TripSheetLineType = lineType;
                head.TripSheetLineTypeId = lineType.Id;
                head.MetricUnitType = metricUnitId is { } muId ? db.Set<MetricUnitType>().Find(muId) : null;
                head.MetricUnitTypeId = metricUnitId;
                head.IsBookingReceipt = def.IsBookingReceipt;
                head.NeedApproval = def.NeedApproval;
                head.NeedBill = def.NeedBill;
                head.IsExpenseHead = def.IsExpenseHead;
                head.IsIncomeHead = def.IsIncomeHead;
                head.IsLedgerRequired = def.IsLedgerRequired;
                head.DefaultPaymentMethod = def.DefaultPaymentMethod;
                continue;
            }

            head = new TripSheetLineHead
            {
                Name = def.Name,
                Code = def.Code,
                TripSheetLineType = lineType,
                TripSheetLineTypeId = lineType.Id,
                MetricUnitTypeId = metricUnitId,
                IsBookingReceipt = def.IsBookingReceipt,
                NeedApproval = def.NeedApproval,
                NeedBill = def.NeedBill,
                IsExpenseHead = def.IsExpenseHead,
                IsIncomeHead = def.IsIncomeHead,
                IsLedgerRequired = def.IsLedgerRequired,
                DefaultPaymentMethod = def.DefaultPaymentMethod
            };
            db.Set<TripSheetLineHead>().Add(head);
            lineHeadDict[key] = head;
        }

        return lineTypeDict;
    }
}