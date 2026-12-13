using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for InspectionHeadFuelType (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/inspection-head-fuel-types")]
public class InspectionHeadFuelTypeController(IEntityService<InspectionHeadFuelType> service) : CrudController<InspectionHeadFuelType>(service)
{
    protected override object EntityId(InspectionHeadFuelType entity) => entity.Id;
}
