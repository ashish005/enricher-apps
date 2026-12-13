using System;
using System.Linq;
using System.Linq.Expressions;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core.Domains;

namespace IMS.CoreEntities
{
    public class OrgSession : OrgEntityAudit
    {
        public int Id { get; set; }
        [StringLength(100)]
        public string Name { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        //  private DateTime CheckStartDate {
        //      get {
        //         if(null == StartDate) {
        //             return new DateTime(FromYear, 04, 01);
        //             //return new DateTime(FromYear, Organization?.Country?.EducationStartMonth ?? 04, 01);// todo
        //         } else {
        //             return StartDate;
        //         }
        //      }
        //  }
        public List<OrgBatch> OrgBatch { get; protected set; } = new List<OrgBatch>();
        // public List<int> MonthsBetweenNoWise(int? interval)
        // {
        //     DateOnly startDate = StartDate;
        //     DateOnly endDate = EndDate;
        //     if(!interval.HasValue) { interval = 1; }
        //     List<int> lst = new List<int>();
        //     DateOnly iterator;
        //     DateOnly limit;

        //     if (endDate > startDate)
        //     {
        //         iterator = new DateOnly(startDate.Year, startDate.Month, 1);
        //         limit = endDate;
        //     }
        //     else
        //     {
        //         iterator = new DateOnly(endDate.Year, endDate.Month, 1);
        //         limit = startDate;
        //     }

        //     var dateTimeFormat = CultureInfo.CurrentCulture.DateTimeFormat;
        //     while (iterator <= limit)
        //     {
        //         //yield return Tuple.Create(iterator.Month, iterator.Year);  
        //         lst.Add(iterator.Month);                
        //         iterator = iterator.AddMonths(interval ?? 1);
        //     }
        //     return lst;
        // }
    }
}
