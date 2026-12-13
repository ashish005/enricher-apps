using System;
using Shared.Core.Domains;

namespace IMS.CoreEntities
{
    public class FeeReminder : OrgEntityAudit
    {
        public int Id { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime AfterDueDate { get; set; }
        public string FirstRemainder { get; set; } = null!;
        public string SecondRemainder { get; set; } = null!;
    }
}
