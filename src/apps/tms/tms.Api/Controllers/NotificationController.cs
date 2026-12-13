using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for Notification (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/notifications")]
public class NotificationController(IEntityService<Notification> service) : CrudController<Notification>(service)
{
    protected override object EntityId(Notification entity) => entity.Id;
}
