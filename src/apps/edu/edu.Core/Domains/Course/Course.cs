using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Shared.Core.Domains;
using IMS.Enums;
namespace IMS.CoreEntities
{
    public class Course : OrgEntityAudit
    {
        public int Id { get; set; }
        public int CountryId { get; set; }
        public int StudyLevelId { get; set; }
        public int StudyStreamId { get; set; }
        public int StudyDegreeId { get; set; }
        public int StudyProgramId { get; set; }
        public StudyQualification Eligibility { get; set; }
        public StudyDivision Division { get; set; }
        public DurationType DurationType { get; set; }
        public StudyDurationTerm DurationTerm { get; set; }
        public string Name { get; set; } = null!;
        public string? Abbreviation { get; set; }
        public string? CourseCode { get; set; }
        public string? ReservationRemark { get; set; }
        public string? AccreditedByInsitute { get; set; }
        public DateTime? AccreditationDate { get; set; }
        public int? ParentId { get; set; }
        public int? DepartmentId { get; set; }
        public int? TotalSeat { get; set; }
        public double? Duration { get; set; }
        public string? Source { get; set; }

        public virtual StudyLevelType StudyLevel { get; set; } = null!;
        public virtual StudyDegreeType StudyDegree { get; set; } = null!;
        public virtual StudyStreamType StudyStream { get; set; } = null!;
        public virtual StudyProgramType StudyProgram { get; set; } = null!;

        public virtual ICollection<CourseSection> Sections { get; set; } = [];
        public virtual ICollection<CourseStudyMode> StudyModes { get; set; } = [];
        //public virtual ICollection<CourseBranchMapping> CourseBranchMapping { get; set; }
        public bool? IsDemo { get; set; }

        public List<int> CourseStudyModeIds()
        {
            return StudyModes.Where(e => e.IsActive && !e.IsDeleted.Equals(true)).Select(m => m.StudyModeTypeId).ToList();
        }

        public List<int> CourseAllStudyModeIds()
        {
            return StudyModes.Where(e => !e.IsDeleted.Equals(true)).Select(m => m.StudyModeTypeId).ToList();
        }

        public string CourseDisplayName
        {
            get
            {
                string levelName = string.Empty;
                if (null != StudyLevel)
                {
                    levelName = "- " + StudyLevel.Name;
                }

                return String.Format("{0} {1}", Name, levelName);
            }
        }
        public object GetGridRow()
        {
            return new
            {
                Id = Id,
                Abbreviation = Abbreviation,
                Name = Name,
                ParentId = ParentId,
                StudyDegreeId = StudyDegreeId,
                TotalSection = Sections.Count(),
                TotalSubjects = Sections.Sum(item => item.Subjects.Count()),
                Sections = Sections.Select(e => new
                {
                    Id = e.Id,
                    Name = e.Name,
                    Code = e.Code,
                    LateralEntryAllowed = e.LateralEntryAllowed
                }),
                IsActive = IsActive,
                IsMasterCourse = (null == ParentId && OrgUnitId.Equals(Guid.Empty))
            };
        }
    }
}
