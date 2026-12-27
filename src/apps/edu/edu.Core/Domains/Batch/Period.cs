using System;
using Shared.Core;

namespace Edu.CoreEntities
{
    public class Period : OrgBranchEntityAudit
    {
        public int Id { get; set; }
        public int ClassId { get; set; }
        public int OrgBatchId { get; set; }
        public int PeriodFrequencyTypeId { get; set; }

        public int DueDay { get; set; }
        public int DueWeekDay { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan CloseTime { get; set; }
    }
}