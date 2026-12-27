using System;
using System.Linq;
using System.Linq.Expressions;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;

namespace Edu.CoreEntities
{
    public class OrgSession : OrgEntityAudit
    {
        public int Id { get; set; }
        [StringLength(100)]
        public string Name { get; set; } = null!;
        public string? Code { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public List<OrgBatch> OrgBatch { get; protected set; } = new List<OrgBatch>();
    }
}
