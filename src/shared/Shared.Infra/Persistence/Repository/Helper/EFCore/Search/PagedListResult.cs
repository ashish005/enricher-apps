using System;
using System.Collections.Generic;
namespace Shared.Infra.Persistence.Repository.Helper.EFCore.Search;
public class PagedGridResult<T>
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = null!;
    public bool HasNext { get; set; }
    public bool HasPrevious { get; set; }
    public long Count { get; set; }
    public List<T> Entities { get; set; } = [];
    public dynamic Data { get; set; } = null!;
}
