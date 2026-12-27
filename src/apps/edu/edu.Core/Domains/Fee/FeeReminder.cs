using System;
using Shared.Core;

namespace Edu.CoreEntities
{
    public class FeeReminder : OrgEntityAudit
    {
        public int Id { get; set; }
        public DateTimeOffset DueDate { get; set; }
        public DateTimeOffset AfterDueDate { get; set; }
        public string FirstRemainder { get; set; } = null!;
        public string SecondRemainder { get; set; } = null!;
    }
}
