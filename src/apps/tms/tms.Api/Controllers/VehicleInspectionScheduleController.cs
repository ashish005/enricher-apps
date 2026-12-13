using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for VehicleInspectionSchedule (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/vehicle-inspection-schedules")]
public class VehicleInspectionScheduleController(IEntityService<VehicleInspectionSchedule> service) : CrudController<VehicleInspectionSchedule>(service)
{
    protected override object EntityId(VehicleInspectionSchedule entity) => entity.Id;
}
