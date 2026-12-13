using System;
using Shared.Core.Domains;

namespace IMS.CoreEntities
{
    public class StudyBoardType : OrgEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public bool IsJuniorBoard { get; set; }
        public bool IsSeniorBoard { get; set; }
        public bool IsGraduateBoard { get; set; }
        public int CountryId { get; set; }
    }
}
