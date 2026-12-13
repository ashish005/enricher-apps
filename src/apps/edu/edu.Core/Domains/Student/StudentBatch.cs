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
        public string ApplicationFormNo { get; set; }
        public string RollNo { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public int OrgClassId { get; set; }
        public int ClassSectionId { get; set; }
        public int CourseId { get; set; }
        public int CourseSectionId { get; set; }
        public int OrgBatchId { get; set; }
        public string LastExamName { get; set; }
        public string LastExamBoard { get; set; }
        public int FeePlanId { get; set; }
        public int? FeeConcessionTypeId { get; set; }
        public string FeeConcessionRemark { get; set; }
        public Student Student { get; set; }
        public OrgClass OrgClass { get; set; }
        public OrgClassSection ClassSection { get; set; }
        public Course Course { get; set; }
        public CourseSection CourseSection { get; set; }
        public OrgBatch OrgBatch { get; set; }
        public FeePlan FeePlan { get; set; }
        public FeeConcessionType FeeConcessionType { get; set; }
        public ICollection<FeeChallan> FeeChallans { get; set; }
        public bool? IsDemo { get; set; }
    }
}
