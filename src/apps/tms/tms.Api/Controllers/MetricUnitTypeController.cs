using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for MetricUnitType (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/metric-unit-types")]
public class MetricUnitTypeController(IEntityService<MetricUnitType> service) : CrudController<MetricUnitType>(service)
{
    protected override object EntityId(MetricUnitType entity) => entity.Id;
}
