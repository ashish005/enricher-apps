using Microsoft.AspNetCore.Mvc;
using TMS.BAL.Services;
using TMS.DomainEntities;

namespace TMS.Api.Controllers;

/// <summary>CRUD for VehicleCertificateType (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/vehicle-certificate-types")]
public class VehicleCertificateTypeController(IEntityService<VehicleCertificateType> service) : CrudController<VehicleCertificateType>(service)
{
    protected override object EntityId(VehicleCertificateType entity) => entity.Id;
}
