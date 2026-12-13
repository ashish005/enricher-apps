using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for FuelType (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/fuel-types")]
public class FuelTypeController(IEntityService<FuelType> service) : CrudController<FuelType>(service)
{
    protected override object EntityId(FuelType entity) => entity.Id;
}
