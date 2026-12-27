using System.Linq;

namespace Edu.BAL.Seed.Catalogs;

/// <summary>Named lookup-master definition keyed by a stable <see cref="Code"/> (name is display only).</summary>
public sealed record NamedMasterDefinition(string Code, string Name);

/// <summary>Study mode definition.</summary>
public sealed record StudyModeDefinition(string Code, string Name, bool IsDefault, int SortOrder);

/// <summary>Study level definition (region-neutral), keyed by <see cref="Code"/>.</summary>
public sealed record StudyLevelDefinition(string Code, string Name, int SortOrder);

/// <summary>Study program definition, linked to a level by the level's catalog <see cref="LevelCode"/>.</summary>
public sealed record StudyProgramDefinition(string Code, string LevelCode, string Name);

/// <summary>Study program definition scoped to a country.</summary>
public sealed record CountryStudyProgramDefinition(string Code, string LevelCode, string Name, string CountryCode);

/// <summary>Study board definition (jurisdiction-specific rows live in seed data only).</summary>
public sealed record StudyBoardDefinition(string Code, string Name, string ShortName, bool IsJuniorBoard, bool IsSeniorBoard, string CountryCode);

/// <summary>Fee type definition scoped to a country (Tier C operational master).</summary>
public sealed record FeeTypeDefinition(
    string Code,
    string Name,
    decimal Amount,
    decimal TaxAmount,
    bool IsRefundable,
    string? ExternalAccountRef,
    int SortOrder,
    int? DefaultDay,
    int? DefaultMonth,
    string FrequencyType,
    string? DepositDurationType,
    string? CountryCode);

/// <summary>Static edu master catalog (data only — the catalog way, mirroring
/// enricher-ai-extension's Seeder/Catalogs). Every record carries a stable
/// <c>Code</c> used for matching/upserts — names are display labels and may be
/// localized per country without breaking relations. Jurisdiction-specific rows
/// are filtered by <c>CountryCode</c>; country id 0 = region-neutral until real
/// ai-extension country ids are synced.
/// </summary>
public static class EduMasterCatalog
{
    public static IReadOnlyList<NamedMasterDefinition> ReservationCategories =>
    [
        new("RSC-GEN", "General"),
        new("RSC-OBC", "Other Backward Classes"),
        new("RSC-SC", "Scheduled Caste"),
        new("RSC-ST", "Scheduled Tribe"),
        new("RSC-EWS", "Economically Weaker Section"),
    ];

    public static IReadOnlyList<StudyModeDefinition> StudyModes =>
    [
        new("MODE-REG", "Regular", true, 1),
        new("MODE-DIST", "Distance", false, 2),
        new("MODE-ONL", "Online", false, 3),
    ];

    public static IReadOnlyList<StudyLevelDefinition> StudyLevels =>
    [
        new("LVL-PRI", "Primary", 1),
        new("LVL-SEC", "Secondary", 2),
        new("LVL-SEN-SEC", "Senior Secondary", 3),
        new("LVL-DIP", "Diploma", 4),
        new("LVL-UG", "Undergraduate", 5),
        new("LVL-PG", "Postgraduate", 6),
        new("LVL-PHD", "Doctorate", 7),
    ];

    public static IReadOnlyList<StudyProgramDefinition> StudyPrograms =>
    [
        new("PRG-PRI", "LVL-PRI", "Primary School"),
        new("PRG-MID", "LVL-PRI", "Middle School"),
        new("PRG-HS", "LVL-SEC", "High School"),
        new("PRG-INT", "LVL-SEN-SEC", "Intermediate"),
        new("PRG-DIP", "LVL-DIP", "Diploma"),
        new("PRG-BACH", "LVL-UG", "Bachelor Degree"),
        new("PRG-MAST", "LVL-PG", "Master Degree"),
        new("PRG-PHD", "LVL-PHD", "PhD"),
    ];

    public static IReadOnlyList<CountryStudyProgramDefinition> CountryStudyPrograms =>
    [
        new("PRG-PRI", "LVL-PRI", "Primary School", "IN"),
        new("PRG-MID", "LVL-PRI", "Middle School", "IN"),
        new("PRG-HS", "LVL-SEC", "High School", "IN"),
        new("PRG-INT", "LVL-SEN-SEC", "Intermediate", "IN"),
        new("PRG-DIP", "LVL-DIP", "Diploma", "IN"),
        new("PRG-BACH", "LVL-UG", "Bachelor Degree", "IN"),
        new("PRG-MAST", "LVL-PG", "Master Degree", "IN"),
        new("PRG-PHD", "LVL-PHD", "PhD", "IN"),
    ];

    public static IReadOnlyList<NamedMasterDefinition> StudyStreams =>
    [
        new("STR-SCI", "Science"), new("STR-COM", "Commerce"),
        new("STR-HUM", "Humanities"), new("STR-GEN", "General"),
    ];

    public static IReadOnlyList<NamedMasterDefinition> StudyDegrees =>
    [
        new("DEG-BA", "B.A."), new("DEG-BSC", "B.Sc."), new("DEG-BCOM", "B.Com"),
        new("DEG-BE", "B.E. / B.Tech"), new("DEG-MA", "M.A."), new("DEG-MSC", "M.Sc."),
        new("DEG-MCOM", "M.Com"), new("DEG-MTECH", "M.Tech"),
    ];

    public static IReadOnlyList<StudyBoardDefinition> StudyBoards =>
    [
        new("BRD-CBSE", "Central Board of Secondary Education", "CBSE", true, true, "IN"),
        new("BRD-ICSE", "Council for the Indian School Certificate Examinations", "ICSE", true, true, "IN"),
        new("BRD-STATE", "State Board", "State Board", true, true, "IN"),
        new("BRD-IB", "International Baccalaureate", "IB", false, true, "IN"),
        new("BRD-CIE", "Cambridge Assessment International Education", "Cambridge", false, true, "IN"),
    ];

    public static IReadOnlyList<FeeTypeDefinition> FeeTypes =>
    [
        new("FEE-TUITION", "Tuition Fee", 50000m, 0m, false, null, 1, null, null, "Monthly", "Monthly", "IN"),
        new("FEE-ADMISSION", "Admission Fee", 10000m, 0m, false, null, 2, null, null, "Yearly", "Yearly", "IN"),
        new("FEE-EXAM", "Examination Fee", 5000m, 0m, false, null, 3, null, null, "Yearly", "Yearly", "IN"),
        new("FEE-TRANSPORT", "Transport Fee", 12000m, 0m, false, null, 4, null, null, "Monthly", "Monthly", "IN"),
        new("FEE-LAB", "Lab Fee", 3000m, 0m, false, null, 5, null, null, "Yearly", "Yearly", "IN"),
        new("FEE-LIBRARY", "Library Fee", 2000m, 0m, false, null, 6, null, null, "Yearly", "Yearly", "IN"),
        new("FEE-SPORTS", "Sports & Activities Fee", 4000m, 0m, false, null, 7, null, null, "Yearly", "Yearly", "IN"),
    ];

    public static void ValidateCatalog()
    {
        EnsureUniqueCodes(ReservationCategories.Select(x => x.Code), "ReservationCategories");
        EnsureUniqueCodes(StudyModes.Select(x => x.Code), "StudyModes");
        EnsureUniqueCodes(StudyLevels.Select(x => x.Code), "StudyLevels");
        EnsureUniqueCodes(StudyStreams.Select(x => x.Code), "StudyStreams");
        EnsureUniqueCodes(StudyDegrees.Select(x => x.Code), "StudyDegrees");
        EnsureUniqueCodes(StudyBoards.Select(x => x.Code), "StudyBoards");
        EnsureUniqueCodes(FeeTypes.Select(x => x.Code), "FeeTypes");
        EnsureUniqueCodes(StudyPrograms.Select(x => x.Code), "StudyPrograms");
        EnsureUniqueCodes(CountryStudyPrograms.Select(x => x.Code), "CountryStudyPrograms");

        var levelCodes = StudyLevels.Select(x => x.Code).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var program in StudyPrograms.Concat(CountryStudyPrograms.Select(p => new StudyProgramDefinition(p.Code, p.LevelCode, p.Name))))
        {
            if (!levelCodes.Contains(program.LevelCode))
                throw new InvalidOperationException($"StudyProgram '{program.Name}' references unknown level code '{program.LevelCode}' in EduMasterCatalog.");
        }

        foreach (var feeType in FeeTypes)
        {
            if (string.IsNullOrEmpty(feeType.CountryCode))
                throw new InvalidOperationException($"FeeType '{feeType.Name}' must have a valid CountryCode.");
        }
    }

    private static void EnsureUniqueCodes(IEnumerable<string> codes, string list)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var code in codes)
        {
            if (string.IsNullOrWhiteSpace(code) || !seen.Add(code.Trim()))
                throw new InvalidOperationException($"Duplicate or empty code '{code}' in EduMasterCatalog.{list}.");
        }
    }
}
