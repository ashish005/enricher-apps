using System;
using System.Collections.Generic;
using System.Linq.Expressions;
namespace Shared.Infra.Persistence.Repository.Helper.EFCore.Search;
public class SearchQuery<T>
{
    public SearchQuery()
    {
        Filters = new List<Expression<Func<T, bool>>>();
        CustomQueryFilters = new List<Expression<Func<T, dynamic>>>();
        SortCriterias = new List<ISortCriteria<T>>();
    }

    public List<Expression<Func<T, bool>>> Filters { get; protected set; }
    public List<Expression<Func<T, dynamic>>> CustomQueryFilters { get; protected set; }
    public List<ISortCriteria<T>> SortCriterias { get; protected set; }

    public void AddCustomQueryFilters(Expression<Func<T, dynamic>> filter) => CustomQueryFilters.Add(filter);
    public void AddFilter(Expression<Func<T, Boolean>> filter) => Filters.Add(filter);
    public void AddSortCriteria(ISortCriteria<T> sortCriteria) => SortCriterias.Add(sortCriteria);

    public string Columns { get; set; } = null!;
    public string IncludeProperties { get; set; } = null!;
    public int Skip { get; set; }
    public int Take { get; set; }
    public bool IgnoreGlobalQueryFilters { get; set; }
}

public interface ISortCriteria<T>
{
    IOrderedQueryable<T> ApplyOrdering(IQueryable<T> sequence, bool thenBy);
}

public class CommonSearchParams
{
    public int Skip { get; set; }
    public int Take { get; set; }
    public string SortBy { get; set; } = "CreatedDate";
    public SortDirection SortDirection { get; set; } = SortDirection.Descending;
}

public enum SortDirection { Ascending, Descending }
