using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for VehicleContractor (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/vehicle-contractors")]
public class VehicleContractorController(IEntityService<VehicleContractor> service) : CrudController<VehicleContractor>(service)
{
    protected override object EntityId(VehicleContractor entity) => entity.Id;
}
