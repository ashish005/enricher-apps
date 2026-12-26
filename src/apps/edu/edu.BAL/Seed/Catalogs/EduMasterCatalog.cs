using System.Linq;

namespace Edu.BAL.Seed.Catalogs;

/// <summary>Named lookup-master definition (person classification / frequency lists).</summary>
public sealed record NamedMasterDefinition(string Name);

/// <summary>Study mode definition.</summary>
public sealed record StudyModeDefinition(string Name, bool IsDefault, int SortOrder);

/// <summary>Study level definition (region-neutral).</summary>
public sealed record StudyLevelDefinition(string Name, int SortOrder);

/// <summary>Study program definition, linked to a level by catalog name.</summary>
public sealed record StudyProgramDefinition(string LevelName, string Name);

/// <summary>Study program definition scoped to a country.</summary>
public sealed record CountryStudyProgramDefinition(string LevelName, string Name, string CountryCode);

/// <summary>Study board definition (jurisdiction-specific rows live in seed data only).</summary>
public sealed record StudyBoardDefinition(string Name, string ShortName, bool IsJuniorBoard, bool IsSeniorBoard, string CountryCode);

/// <summary>Fee type definition scoped to a country (Tier C operational master).</summary>
public sealed record FeeTypeDefinition(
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
/// enricher-ai-extension's Seeder/Catalogs). Jurisdiction-specific labels are seed
/// data, never schema. CountryId 0 = region-neutral; 1 = launch-country placeholder
/// IN (same convention as tms) until real ai-extension country ids are synced.
/// </summary>
public static class EduMasterCatalog
{
    public static IReadOnlyList<NamedMasterDefinition> ReservationCategories =>
    [
        new("General"),
        new("Other Backward Classes"),
        new("Scheduled Caste"),
        new("Scheduled Tribe"),
        new("Economically Weaker Section"),
    ];

    public static IReadOnlyList<StudyModeDefinition> StudyModes =>
    [
        new("Regular", true, 1),
        new("Distance", false, 2),
        new("Online", false, 3),
    ];

    public static IReadOnlyList<StudyLevelDefinition> StudyLevels =>
    [
        new("Primary", 1),
        new("Secondary", 2),
        new("Senior Secondary", 3),
        new("Diploma", 4),
        new("Undergraduate", 5),
        new("Postgraduate", 6),
        new("Doctorate", 7),
    ];

    public static IReadOnlyList<StudyProgramDefinition> StudyPrograms =>
    [
        new("Primary", "Primary School"),
        new("Primary", "Middle School"),
        new("Secondary", "High School"),
        new("Senior Secondary", "Intermediate"),
        new("Diploma", "Diploma"),
        new("Undergraduate", "Bachelor Degree"),
        new("Postgraduate", "Master Degree"),
        new("Doctorate", "PhD"),
    ];

    public static IReadOnlyList<CountryStudyProgramDefinition> CountryStudyPrograms =>
    [
        new("Primary", "Primary School", "IN"),
        new("Primary", "Middle School", "IN"),
        new("Secondary", "High School", "IN"),
        new("Senior Secondary", "Intermediate", "IN"),
        new("Diploma", "Diploma", "IN"),
        new("Undergraduate", "Bachelor Degree", "IN"),
        new("Postgraduate", "Master Degree", "IN"),
        new("Doctorate", "PhD", "IN"),
    ];

    public static IReadOnlyList<NamedMasterDefinition> StudyStreams =>
    [
        new("Science"), new("Commerce"), new("Humanities"), new("General"),
    ];

    public static IReadOnlyList<NamedMasterDefinition> StudyDegrees =>
    [
        new("B.A."), new("B.Sc."), new("B.Com"), new("B.E. / B.Tech"),
        new("M.A."), new("M.Sc."), new("M.Com"), new("M.Tech"),
    ];

    public static IReadOnlyList<StudyBoardDefinition> StudyBoards =>
    [
        new("Central Board of Secondary Education", "CBSE", true, true, "IN"),
        new("Council for the Indian School Certificate Examinations", "ICSE", true, true, "IN"),
        new("State Board", "State Board", true, true, "IN"),
        new("International Baccalaureate", "IB", false, true, "IN"),
        new("Cambridge Assessment International Education", "Cambridge", false, true, "IN"),
    ];

    public static IReadOnlyList<FeeTypeDefinition> FeeTypes =>
    [
        new("Tuition Fee", 50000m, 0m, false, null, 1, null, null, "Monthly", "Monthly", "IN"),
        new("Admission Fee", 10000m, 0m, false, null, 2, null, null, "Yearly", "Yearly", "IN"),
        new("Examination Fee", 5000m, 0m, false, null, 3, null, null, "Yearly", "Yearly", "IN"),
        new("Transport Fee", 12000m, 0m, false, null, 4, null, null, "Monthly", "Monthly", "IN"),
    ];

    public static void ValidateCatalog()
    {
        EnsureUnique(ReservationCategories.Select(x => x.Name), "ReservationCategories");
        EnsureUnique(StudyModes.Select(x => x.Name), "StudyModes");
        EnsureUnique(StudyLevels.Select(x => x.Name), "StudyLevels");
        EnsureUnique(StudyStreams.Select(x => x.Name), "StudyStreams");
        EnsureUnique(StudyDegrees.Select(x => x.Name), "StudyDegrees");
        EnsureUnique(StudyBoards.Select(x => x.ShortName), "StudyBoards");

        var levelNames = StudyLevels.Select(x => Normalize(x.Name)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var program in StudyPrograms)
        {
            if (!levelNames.Contains(Normalize(program.LevelName)))
                throw new InvalidOperationException($"StudyProgram '{program.Name}' references unknown level '{program.LevelName}' in EduMasterCatalog.");
        }

        foreach (var program in CountryStudyPrograms)
        {
            if (!levelNames.Contains(Normalize(program.LevelName)))
                throw new InvalidOperationException($"CountryStudyProgram '{program.Name}' (country {program.CountryCode}) references unknown level '{program.LevelName}' in EduMasterCatalog.");
        }

        foreach (var feeType in FeeTypes)
        {
            if (string.IsNullOrEmpty(feeType.CountryCode))
                throw new InvalidOperationException($"FeeType '{feeType.Name}' must have a valid CountryCode.");
        }
    }

    private static void EnsureUnique(IEnumerable<string> names, string list)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var name in names)
        {
            if (!seen.Add(Normalize(name)))
                throw new InvalidOperationException($"Duplicate entry '{name}' in EduMasterCatalog.{list}.");
        }
    }

    private static string Normalize(string value) => value.Trim();
}
