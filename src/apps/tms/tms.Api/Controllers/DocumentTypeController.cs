using Microsoft.AspNetCore.Mvc;
using Shared.Core;
using TMS.BAL.Services;
using TMS.DomainEntities.Rental;


namespace TMS.Api.Controllers;

/// <summary>CRUD for DocumentType (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/document-types")]
public class DocumentTypeController(IEntityService<DocumentType> service) : CrudController<DocumentType>(service)
{
    protected override object EntityId(DocumentType entity) => entity.Id;
}
