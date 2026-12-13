namespace Edu.BAL.Seed.Catalogs;

/// <summary>Named lookup-master definition (person classification / frequency lists).</summary>
public sealed record NamedMasterDefinition(string Name);

/// <summary>Study mode definition.</summary>
public sealed record StudyModeDefinition(string Name, bool IsDefault, int SortOrder);

/// <summary>Study level definition (region-neutral).</summary>
public sealed record StudyLevelDefinition(string Name, int SortOrder);

/// <summary>Study program definition, linked to a level by catalog name.</summary>
public sealed record StudyProgramDefinition(string LevelName, string Name);

/// <summary>Study board definition (jurisdiction-specific rows live in seed data only).</summary>
public sealed record StudyBoardDefinition(string Name, string ShortName, bool IsJuniorBoard, bool IsSeniorBoard, int CountryId);

/// <summary>
/// Static edu master catalog (data only — the catalog way, mirroring
/// enricher-ai-extension's Seeder/Catalogs). Jurisdiction-specific labels are seed
/// data, never schema. CountryId 0 = region-neutral; 1 = launch-country placeholder
/// IN (same convention as tms) until real ai-extension country ids are synced.
/// </summary>
public static class EduMasterCatalog
{
    public static IReadOnlyList<NamedMasterDefinition> Genders =>
    [
        new("Male"), new("Female"), new("Other"),
    ];

    public static IReadOnlyList<NamedMasterDefinition> MaritalStatuses =>
    [
        new("Single"), new("Married"), new("Divorced"), new("Widowed"),
    ];

    public static IReadOnlyList<NamedMasterDefinition> BloodGroups =>
    [
        new("A+"), new("A-"), new("B+"), new("B-"), new("AB+"), new("AB-"), new("O+"), new("O-"),
    ];

    public static IReadOnlyList<NamedMasterDefinition> ReservationCategories =>
    [
        new("General"), new("Other Backward Classes"), new("Scheduled Caste"),
        new("Scheduled Tribe"), new("Economically Weaker Section"),
    ];

    public static IReadOnlyList<NamedMasterDefinition> FrequencyTypes =>
    [
        new("Weekly"), new("Monthly"), new("Quarterly"), new("Half Yearly"), new("Yearly"),
    ];

    public static IReadOnlyList<StudyModeDefinition> StudyModes =>
    [
        new("Regular", true, 1), new("Distance", false, 2), new("Online", false, 3),
    ];

    public static IReadOnlyList<StudyLevelDefinition> StudyLevels =>
    [
        new("Primary", 1), new("Secondary", 2), new("Senior Secondary", 3),
        new("Diploma", 4), new("Undergraduate", 5), new("Postgraduate", 6), new("Doctorate", 7),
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
        new("Central Board of Secondary Education", "CBSE", true, true, 1),
        new("Council for the Indian School Certificate Examinations", "ICSE", true, true, 1),
        new("State Board", "State Board", true, true, 1),
        new("International Baccalaureate", "IB", false, true, 1),
        new("Cambridge Assessment International Education", "Cambridge", false, true, 1),
    ];

    public static void ValidateCatalog()
    {
        EnsureUnique(Genders.Select(x => x.Name), "Genders");
        EnsureUnique(MaritalStatuses.Select(x => x.Name), "MaritalStatuses");
        EnsureUnique(BloodGroups.Select(x => x.Name), "BloodGroups");
        EnsureUnique(ReservationCategories.Select(x => x.Name), "ReservationCategories");
        EnsureUnique(FrequencyTypes.Select(x => x.Name), "FrequencyTypes");
        EnsureUnique(StudyModes.Select(x => x.Name), "StudyModes");
        EnsureUnique(StudyLevels.Select(x => x.Name), "StudyLevels");
        EnsureUnique(StudyStreams.Select(x => x.Name), "StudyStreams");
        EnsureUnique(StudyDegrees.Select(x => x.Name), "StudyDegrees");
        EnsureUnique(StudyBoards.Select(x => x.ShortName), "StudyBoards");

        var levelNames = StudyLevels.Select(x => Normalize(x.Name)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var program in StudyPrograms)
        {
            if (!levelNames.Contains(Normalize(program.LevelName)))
                throw new InvalidOperationException(
                    $"StudyProgram '{program.Name}' references unknown level '{program.LevelName}' in EduMasterCatalog.");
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
