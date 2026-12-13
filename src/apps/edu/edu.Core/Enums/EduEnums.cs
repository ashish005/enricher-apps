namespace IMS.Enums
{
    /// <summary>Legacy BAS audit status (edu entities carry a Status column, matching the old BAS base).</summary>
    public enum OrgStatusEnum
    {
        None = 0,
        Active = 1,
        Inactive = 2,
    }

    public enum CalculationTypeEnum
    {
        Fixed = 1,
        Percentage = 2,
    }

    public enum PenaltyFrequencyEnum
    {
        Daily = 1,
        DayRange = 2,
        Monthly = 3,
        Yearly = 4,
    }

    public enum DepositDurationTypeEnum
    {
        Monthly = 1,
        Quarterly = 2,
        Yearly = 3,
        CourseDuration = 4,
    }

    public enum StudyQualification
    {
        HigherSecondary = 1,
        Graduate = 2,
        PostGraduate = 3,
        Doctorate = 4,
    }

    public enum StudyDivision
    {
        First = 1,
        Second = 2,
        Third = 3,
        Pass = 4,
    }

    public enum DurationType
    {
        FullTime = 1,
        PartTime = 2,
        Distance = 3,
    }

    public enum StudyDurationTerm
    {
        Semester = 1,
        Year = 2,
        Month = 3,
        Trimester = 4,
    }
}
