using Microsoft.AspNetCore.Mvc;
using TMS.BAL.Services;
using TMS.DomainEntities;

namespace TMS.Api.Controllers;

/// <summary>CRUD for VehicleCertification (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/vehicle-certifications")]
public class VehicleCertificationController(IEntityService<VehicleCertification> service) : CrudController<VehicleCertification>(service)
{
    protected override object EntityId(VehicleCertification entity) => entity.Id;
}
