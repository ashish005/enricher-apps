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
            .ToDictionary(x => x.Name, StringComparer.OrdinalIgnoreCase);

        foreach (var def in TripSheetCatalog.LineTypes)
        {
            if (lineTypeDict.TryGetValue(def.Name, out var entity))
            {
                entity.Name = def.Name;
                continue;
            }

            entity = new TripSheetLineType { OrgUnitId = orgId, Name = def.Name };
            db.Set<TripSheetLineType>().Add(entity);
            lineTypeDict[entity.Name] = entity;
        }

        var metricUnitDict = (await db.Set<MetricUnitType>()
            .Where(x => x.OrgUnitId == orgId)
            .ToListAsync(ct))
            .ToDictionary(x => x.Name, StringComparer.OrdinalIgnoreCase);

        var lineHeadDict = (await db.Set<TripSheetLineHead>()
            .Where(x => x.OrgUnitId == orgId)
            .ToListAsync(ct))
            .ToDictionary(x => $"{x.Name}|{x.TripSheetLineTypeId}", StringComparer.OrdinalIgnoreCase);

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

            var key = $"{def.Name}|{lineType.Id}";
            if (lineHeadDict.TryGetValue(key, out var head))
            {
                head.TripSheetLineTypeId = lineType.Id;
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
                OrgUnitId = orgId,
                Name = def.Name,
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