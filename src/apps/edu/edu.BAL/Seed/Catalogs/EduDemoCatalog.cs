using System;
using Edu.CoreEntities;
using IMS.Enums;

namespace Edu.BAL.Seed.Catalogs;

/// <summary>
/// Static edu demo catalog (data only) — makes SeedDemoAsync manageable.
/// Every record carries a stable <c>Code</c>; relations reference other records
/// by code (session/mode/level/program/stream/degree/fee-type/course), never by
/// display name — names can be localized per country without breaking seeds.
/// </summary>
public static class EduDemoCatalog
{
    // ---------- Academic year ----------
    public sealed record OrgSessionDemo(string Code, string Name, DateOnly StartDate, DateOnly EndDate);
    public static readonly OrgSessionDemo[] OrgSessions =
    [
        new("SES-2026-27", "2026-27", new DateOnly(2026, 4, 1), new DateOnly(2027, 3, 31)),
        new("SES-2027-28", "2027-28", new DateOnly(2027, 4, 1), new DateOnly(2028, 3, 31)),
    ];

    // ---------- Batches (year-group sections of a session) ----------
    public sealed record OrgBatchDemo(string Code, string Name, string SessionCode, string StudyModeCode, DateOnly StartDate, bool IsDemo);
    public static readonly OrgBatchDemo[] OrgBatches =
    [
        new("BAT-G9-2627", "Grade 9 - 2026-27", "SES-2026-27", "MODE-REG", new DateOnly(2026, 4, 1), true),
        new("BAT-G10-2627", "Grade 10 - 2026-27", "SES-2026-27", "MODE-REG", new DateOnly(2026, 4, 1), true),
        new("BAT-G11-2627", "Grade 11 - 2026-27", "SES-2026-27", "MODE-REG", new DateOnly(2026, 4, 1), true),
        new("BAT-G12-2627", "Grade 12 - 2026-27", "SES-2026-27", "MODE-REG", new DateOnly(2026, 4, 1), true),
    ];

    // ---------- Classes & sections ----------
    public sealed record OrgClassDemo(string Code, string Name, string StudyModeCode, bool IsDemo);
    public static readonly OrgClassDemo[] OrgClasses =
    [
        new("CLS-G9-A", "Grade 9 - Section A", "MODE-REG", true),
        new("CLS-G10-A", "Grade 10 - Section A", "MODE-REG", true),
        new("CLS-G11-A", "Grade 11 - Section A", "MODE-REG", true),
        new("CLS-G12-A", "Grade 12 - Section A", "MODE-REG", true),
    ];

    public sealed record OrgClassSectionDemo(string Code, string Name, string ClassCode, bool IsDemo);
    public static readonly OrgClassSectionDemo[] OrgClassSections =
    [
        new("SEC-G9-A1", "A-1", "CLS-G9-A", true),
        new("SEC-G10-A1", "A-1", "CLS-G10-A", true),
        new("SEC-G10-A2", "A-2", "CLS-G10-A", true),
        new("SEC-G11-A1", "A-1", "CLS-G11-A", true),
        new("SEC-G12-A1", "A-1", "CLS-G12-A", true),
    ];

    // ---------- Courses (linked to master codes) ----------
    public sealed record CourseDemo(
        string Code,
        string Name,
        string LevelCode,
        string ProgramCode,
        string StreamCode,
        string DegreeCode,
        StudyQualification Eligibility,
        StudyDivision Division,
        DurationType DurationType,
        StudyDurationTerm DurationTerm,
        int Duration,
        bool IsDemo);
    public static readonly CourseDemo[] Courses =
    [
        new("CRS-G9-SCI", "Grade 9 - Science", "LVL-SEC", "PRG-HS", "STR-SCI", "DEG-BSC",
            StudyQualification.HigherSecondary, StudyDivision.First, DurationType.FullTime, StudyDurationTerm.Year, 1, true),
        new("CRS-G10-SCI", "Grade 10 - Science", "LVL-SEC", "PRG-HS", "STR-SCI", "DEG-BSC",
            StudyQualification.HigherSecondary, StudyDivision.First, DurationType.FullTime, StudyDurationTerm.Year, 1, true),
        new("CRS-G10-COM", "Grade 10 - Commerce", "LVL-SEC", "PRG-HS", "STR-COM", "DEG-BCOM",
            StudyQualification.HigherSecondary, StudyDivision.First, DurationType.FullTime, StudyDurationTerm.Year, 1, true),
        new("CRS-G11-SCI", "Grade 11 - Science", "LVL-SEN-SEC", "PRG-INT", "STR-SCI", "DEG-BSC",
            StudyQualification.HigherSecondary, StudyDivision.First, DurationType.FullTime, StudyDurationTerm.Year, 1, true),
        new("CRS-G12-COM", "Grade 12 - Commerce", "LVL-SEN-SEC", "PRG-INT", "STR-COM", "DEG-BCOM",
            StudyQualification.HigherSecondary, StudyDivision.First, DurationType.FullTime, StudyDurationTerm.Year, 1, true),
    ];

    public sealed record CourseSectionDemo(string Code, string Name, string CourseCode, bool IsDemo);
    public static readonly CourseSectionDemo[] CourseSections =
    [
        new("CRSSEC-G9-SCI-A", "A", "CRS-G9-SCI", true),
        new("CRSSEC-G10-SCI-A", "A", "CRS-G10-SCI", true),
        new("CRSSEC-G10-COM-A", "A", "CRS-G10-COM", true),
        new("CRSSEC-G11-SCI-A", "A", "CRS-G11-SCI", true),
        new("CRSSEC-G12-COM-A", "A", "CRS-G12-COM", true),
    ];

    public sealed record SubjectDemo(string Code, string Name, string CourseCode, string CourseSectionCode, bool IsDemo);
    public static readonly SubjectDemo[] Subjects =
    [
        new("SUB-MATH", "Mathematics", "CRS-G9-SCI", "CRSSEC-G9-SCI-A", true),
        new("SUB-SCI", "Science", "CRS-G9-SCI", "CRSSEC-G9-SCI-A", true),
        new("SUB-ENG", "English", "CRS-G9-SCI", "CRSSEC-G9-SCI-A", true),
        new("SUB-SST", "Social Studies", "CRS-G9-SCI", "CRSSEC-G9-SCI-A", true),
        new("SUB-HIN", "Hindi", "CRS-G9-SCI", "CRSSEC-G9-SCI-A", true),
        new("SUB-MATH10", "Mathematics", "CRS-G10-SCI", "CRSSEC-G10-SCI-A", true),
        new("SUB-SCI10", "Science", "CRS-G10-SCI", "CRSSEC-G10-SCI-A", true),
        new("SUB-ENG10", "English", "CRS-G10-SCI", "CRSSEC-G10-SCI-A", true),
        new("SUB-ACC", "Accountancy", "CRS-G10-COM", "CRSSEC-G10-COM-A", true),
        new("SUB-BUS", "Business Studies", "CRS-G10-COM", "CRSSEC-G10-COM-A", true),
        new("SUB-ECO", "Economics", "CRS-G10-COM", "CRSSEC-G10-COM-A", true),
        new("SUB-MATH11", "Mathematics", "CRS-G11-SCI", "CRSSEC-G11-SCI-A", true),
        new("SUB-PHY", "Physics", "CRS-G11-SCI", "CRSSEC-G11-SCI-A", true),
        new("SUB-CHE", "Chemistry", "CRS-G11-SCI", "CRSSEC-G11-SCI-A", true),
        new("SUB-BIO", "Biology", "CRS-G11-SCI", "CRSSEC-G11-SCI-A", true),
        new("SUB-ACC12", "Accountancy", "CRS-G12-COM", "CRSSEC-G12-COM-A", true),
        new("SUB-BUS12", "Business Studies", "CRS-G12-COM", "CRSSEC-G12-COM-A", true),
        new("SUB-ECO12", "Economics", "CRS-G12-COM", "CRSSEC-G12-COM-A", true),
    ];

    // ---------- Fee plans (one per course, session 2026-27, regular mode) ----------
    public sealed record FeePlanDemo(
        string Code, string Name, string SessionCode, string StudyModeCode,
        string LevelCode, string CourseCode, bool IsDemo);
    public static readonly FeePlanDemo[] FeePlans =
    [
        new("FPLAN-G9-SCI", "Grade 9 Science Fee Plan 2026-27", "SES-2026-27", "MODE-REG", "LVL-SEC", "CRS-G9-SCI", true),
        new("FPLAN-G10-SCI", "Grade 10 Science Fee Plan 2026-27", "SES-2026-27", "MODE-REG", "LVL-SEC", "CRS-G10-SCI", true),
        new("FPLAN-G10-COM", "Grade 10 Commerce Fee Plan 2026-27", "SES-2026-27", "MODE-REG", "LVL-SEC", "CRS-G10-COM", true),
        new("FPLAN-G11-SCI", "Grade 11 Science Fee Plan 2026-27", "SES-2026-27", "MODE-REG", "LVL-SEN-SEC", "CRS-G11-SCI", true),
        new("FPLAN-G12-COM", "Grade 12 Commerce Fee Plan 2026-27", "SES-2026-27", "MODE-REG", "LVL-SEN-SEC", "CRS-G12-COM", true),
    ];

    // Fee structure line per plan: (plan code, fee-type code, amount)
    public sealed record FeePlanLineDemo(string PlanCode, string FeeTypeCode, decimal Amount, int SortOrder);
    public static readonly FeePlanLineDemo[] FeePlanLines =
    [
        new("FPLAN-G9-SCI", "FEE-TUITION", 42000m, 1),
        new("FPLAN-G9-SCI", "FEE-EXAM", 3000m, 2),
        new("FPLAN-G9-SCI", "FEE-TRANSPORT", 12000m, 3),
        new("FPLAN-G10-SCI", "FEE-TUITION", 48000m, 1),
        new("FPLAN-G10-SCI", "FEE-EXAM", 3500m, 2),
        new("FPLAN-G10-COM", "FEE-TUITION", 45000m, 1),
        new("FPLAN-G10-COM", "FEE-EXAM", 3500m, 2),
        new("FPLAN-G11-SCI", "FEE-TUITION", 55000m, 1),
        new("FPLAN-G11-SCI", "FEE-EXAM", 4000m, 2),
        new("FPLAN-G11-SCI", "FEE-LAB", 3000m, 3),
        new("FPLAN-G12-COM", "FEE-TUITION", 52000m, 1),
        new("FPLAN-G12-COM", "FEE-EXAM", 4000m, 2),
    ];

    // ---------- Penalty & concession ----------
    public sealed record PenaltyTypeDemo(string Code, string Name);
    public static readonly PenaltyTypeDemo[] PenaltyTypes =
    [
        new("PEN-LATE", "Late Payment Penalty"),
    ];

    public sealed record ConcessionTypeDemo(string Code, string Name, CalculationTypeEnum CalculationType, double CalculationValue, string ReservationCategoryCode);
    public static readonly ConcessionTypeDemo[] ConcessionTypes =
    [
        new("CON-SIB", "Sibling Concession", CalculationTypeEnum.Percentage, 10, "RSC-GEN"),
        new("CON-STAFF", "Staff Ward Concession", CalculationTypeEnum.Percentage, 25, "RSC-GEN"),
    ];

    // ---------- People ----------
    public sealed record EmployeeDemo(string Name, string Email, string Mobile);
    public static readonly EmployeeDemo[] Employees =
    [
        new("Rajesh Sharma", "rajesh.sharma@edudemo.in", "9876543201"),
        new("Priya Iyer", "priya.iyer@edudemo.in", "9876543202"),
        new("Amit Patel", "amit.patel@edudemo.in", "9876543203"),
        new("Sneha Rao", "sneha.rao@edudemo.in", "9876543204"),
        new("Vikram Singh", "vikram.singh@edudemo.in", "9876543205"),
        new("Anita Desai", "anita.desai@edudemo.in", "9876543206"),
        new("Rohit Verma", "rohit.verma@edudemo.in", "9876543207"),
        new("Kavita Joshi", "kavita.joshi@edudemo.in", "9876543208"),
        new("Suresh Kumar", "suresh.kumar@edudemo.in", "9876543209"),
        new("Meera Nair", "meera.nair@edudemo.in", "9876543210"),
    ];

    // Student -> batch/class-section/course-section/fee-plan assignment by codes
    public sealed record StudentDemo(
        string RegNo, string FName, string LName, string Email,
        string BatchCode, string ClassCode, string ClassSectionCode, string CourseCode, string CourseSectionCode, string FeePlanCode,
        string? ConcessionCode, DateOnly DOB);
    public static readonly StudentDemo[] Students =
    [
        new("STU1001", "Arjun", "Mehta", "arjun.mehta@edudemo.in", "BAT-G9-2627", "CLS-G9-A", "SEC-G9-A1", "CRS-G9-SCI", "CRSSEC-G9-SCI-A", "FPLAN-G9-SCI", "CON-SIB", new DateOnly(2012, 3, 14)),
        new("STU1002", "Kavya", "Nair", "kavya.nair@edudemo.in", "BAT-G9-2627", "CLS-G9-A", "SEC-G9-A1", "CRS-G9-SCI", "CRSSEC-G9-SCI-A", "FPLAN-G9-SCI", null, new DateOnly(2012, 7, 22)),
        new("STU1003", "Rohan", "Das", "rohan.das@edudemo.in", "BAT-G9-2627", "CLS-G9-A", "SEC-G9-A1", "CRS-G9-SCI", "CRSSEC-G9-SCI-A", "FPLAN-G9-SCI", null, new DateOnly(2012, 1, 9)),
        new("STU1004", "Ananya", "Das", "ananya.das@edudemo.in", "BAT-G9-2627", "CLS-G9-A", "SEC-G9-A1", "CRS-G9-SCI", "CRSSEC-G9-SCI-A", "FPLAN-G9-SCI", "CON-SIB", new DateOnly(2012, 11, 30)),
        new("STU1005", "Siddharth", "Rao", "siddharth.rao@edudemo.in", "BAT-G9-2627", "CLS-G9-A", "SEC-G9-A1", "CRS-G9-SCI", "CRSSEC-G9-SCI-A", "FPLAN-G9-SCI", null, new DateOnly(2012, 5, 5)),
        new("STU1006", "Isha", "Kapoor", "isha.kapoor@edudemo.in", "BAT-G10-2627", "CLS-G10-A", "SEC-G10-A1", "CRS-G10-SCI", "CRSSEC-G10-SCI-A", "FPLAN-G10-SCI", null, new DateOnly(2011, 8, 18)),
        new("STU1007", "Karan", "Malhotra", "karan.malhotra@edudemo.in", "BAT-G10-2627", "CLS-G10-A", "SEC-G10-A1", "CRS-G10-SCI", "CRSSEC-G10-SCI-A", "FPLAN-G10-SCI", "CON-SIB", new DateOnly(2011, 2, 27)),
        new("STU1008", "Divya", "Sharma", "divya.sharma@edudemo.in", "BAT-G10-2627", "CLS-G10-A", "SEC-G10-A1", "CRS-G10-COM", "CRSSEC-G10-COM-A", "FPLAN-G10-COM", null, new DateOnly(2011, 10, 3)),
        new("STU1009", "Nikhil", "Jain", "nikhil.jain@edudemo.in", "BAT-G10-2627", "CLS-G10-A", "SEC-G10-A2", "CRS-G10-COM", "CRSSEC-G10-COM-A", "FPLAN-G10-COM", null, new DateOnly(2011, 6, 21)),
        new("STU1010", "Pooja", "Reddy", "pooja.reddy@edudemo.in", "BAT-G10-2627", "CLS-G10-A", "SEC-G10-A2", "CRS-G10-SCI", "CRSSEC-G10-SCI-A", "FPLAN-G10-SCI", "CON-STAFF", new DateOnly(2011, 12, 12)),
        new("STU1011", "Aarav", "Singh", "aarav.singh@edudemo.in", "BAT-G11-2627", "CLS-G11-A", "SEC-G11-A1", "CRS-G11-SCI", "CRSSEC-G11-SCI-A", "FPLAN-G11-SCI", null, new DateOnly(2010, 4, 8)),
        new("STU1012", "Diya", "Patel", "diya.patel@edudemo.in", "BAT-G11-2627", "CLS-G11-A", "SEC-G11-A1", "CRS-G11-SCI", "CRSSEC-G11-SCI-A", "FPLAN-G11-SCI", null, new DateOnly(2010, 9, 16)),
        new("STU1013", "Vihaan", "Kumar", "vihaan.kumar@edudemo.in", "BAT-G11-2627", "CLS-G11-A", "SEC-G11-A1", "CRS-G11-SCI", "CRSSEC-G11-SCI-A", "FPLAN-G11-SCI", "CON-SIB", new DateOnly(2010, 1, 25)),
        new("STU1014", "Aadhya", "Gupta", "aadhya.gupta@edudemo.in", "BAT-G12-2627", "CLS-G12-A", "SEC-G12-A1", "CRS-G12-COM", "CRSSEC-G12-COM-A", "FPLAN-G12-COM", null, new DateOnly(2009, 7, 11)),
        new("STU1015", "Arnav", "Shah", "arnav.shah@edudemo.in", "BAT-G12-2627", "CLS-G12-A", "SEC-G12-A1", "CRS-G12-COM", "CRSSEC-G12-COM-A", "FPLAN-G12-COM", null, new DateOnly(2009, 3, 19)),
    ];
}
