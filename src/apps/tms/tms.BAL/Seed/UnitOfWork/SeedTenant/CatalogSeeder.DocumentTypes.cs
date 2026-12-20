using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Shared.Core;
using TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;
using TMS.DomainEntities;
using TMS.Enums;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;

public sealed partial class CatalogSeeder
{
    public async Task<Dictionary<string, DocumentType>> SeedDocumentTypesAsync(SeedTenantReq request, CancellationToken ct = default)
    {
        Guid orgId = request.OrgId;
        //int countryId = request.CountryId;
        string countryCode = request.CountryCode;
        var catalog = CountryCatalog.GetByCode(countryCode);
        var byCode = (await db.Set<DocumentType>()
            .Where(x => x.OrgUnitId == orgId && x.Code != null)
            .ToListAsync(ct))
            .ToDictionary(x => x.Code!, StringComparer.OrdinalIgnoreCase);

        foreach (var def in catalog.Documents)
        {
            if (byCode.TryGetValue(def.Code, out var entity))
            {
                entity.Code = def.Code;
                entity.Name = def.Name;
                entity.Category = def.Category;
                entity.IsRequired = def.Required;
                entity.VerificationMethod = def.VerificationMethod;
                entity.ValidationPattern = def.ValidationPattern;
                entity.RequiresPhoto = def.Category != DocumentCategory.Photograph;
                entity.SortOrder = GetDocumentSortOrder(def.Category);
                continue;
            }

            entity = new DocumentType
            {
                Code = def.Code,
                Name = def.Name,
                Category = def.Category,
                IsRequired = def.Required,
                VerificationMethod = def.VerificationMethod,
                ValidationPattern = def.ValidationPattern,
                RequiresPhoto = def.Category != DocumentCategory.Photograph,
                SortOrder = GetDocumentSortOrder(def.Category)
            };
            db.Set<DocumentType>().Add(entity);
            byCode[entity.Code] = entity;
        }

        return byCode;
    }

    private static int GetDocumentSortOrder(DocumentCategory category) => category switch
    {
        DocumentCategory.IdentityProof => 1,
        DocumentCategory.DrivingLicense => 2,
        DocumentCategory.AddressProof => 3,
        DocumentCategory.VehicleRelated => 4,
        DocumentCategory.IncomeProof => 5,
        DocumentCategory.EmploymentProof => 6,
        DocumentCategory.Photograph => 7,
        DocumentCategory.Other => 8,
        _ => 99,
    };
}