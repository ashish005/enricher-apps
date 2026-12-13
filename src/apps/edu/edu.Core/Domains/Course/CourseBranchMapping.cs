using System;
using System.Linq;
using IMS.Enums;
using Shared.Core.Domains;

namespace IMS.CoreEntities
{
    public class CourseBranchMapping : OrgBranchEntityAudit
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public bool IsRunning { get; set; }
        public virtual Course Course { get; set; } = null!;

        public object GetGridRow()
        {
            Course r = Course;
            return new
            {
                Id = r.Id,
                Abbreviation = r.Abbreviation,
                Name = r.Name,
                ParentId = r.ParentId,
                StudyDegreeId = r.StudyDegreeId,
                TotalSection = r.Sections?.Count(),
                TotalSubjects = r.Sections?.Sum(item => item.Subjects.Count()),
                Sections = (r.Sections ?? Array.Empty<CourseSection>()).Select(e => new
                {
                    Id = e.Id,
                    Name = e.Name,
                    Code = e.Code,
                    LateralEntryAllowed = e.LateralEntryAllowed
                }),
                IsActive = r.IsActive,
                IsRunning = IsRunning,
                IsMasterCourse = (null == r.ParentId && r.OrgUnitId.Equals(Guid.Empty)),

                StudyDegree = r.StudyDegree?.Name,
                StudyLevel = r.StudyLevel?.Name,
                StudyStream = r.StudyStream?.Name,
                StudyProgram = r.StudyProgram?.Name,
            };
        }
    }
}
