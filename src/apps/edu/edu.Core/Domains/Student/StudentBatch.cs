using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

using Shared.Core.Domains;
using IMS.Services;
using IMS.Enums;
namespace IMS.CoreEntities
{
    public class StudentBatch : OrgEntityAudit
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
        public Guid? LastExamResultDocumentId { get; set; }
        public string ApplicationFormNo { get; set; } = null!;
        public string RollNo { get; set; } = null!;
        public DateTime EnrollmentDate { get; set; }
        public int OrgClassId { get; set; }
        public int ClassSectionId { get; set; }
        public int CourseId { get; set; }
        public int CourseSectionId { get; set; }
        public int OrgBatchId { get; set; }
        public string LastExamName { get; set; } = null!;
        public string LastExamBoard { get; set; } = null!;
        public int FeePlanId { get; set; }
        public int? FeeConcessionTypeId { get; set; }
        public string FeeConcessionRemark { get; set; } = null!;
        public Student Student { get; set; } = null!;
        public OrgClass OrgClass { get; set; } = null!;
        public OrgClassSection ClassSection { get; set; } = null!;
        public Course Course { get; set; } = null!;
        public CourseSection CourseSection { get; set; } = null!;
        public OrgBatch OrgBatch { get; set; } = null!;
        public FeePlan FeePlan { get; set; } = null!;
        public FeeConcessionType FeeConcessionType { get; set; } = null!;
        public ICollection<FeeChallan> FeeChallans { get; set; } = new List<FeeChallan>();
        public bool? IsDemo { get; set; }
    }
}
