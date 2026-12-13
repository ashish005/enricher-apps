using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;

namespace TMS.DomainEntities.Reference;

/// <summary>
/// Minimal country reference row (Phase 3.1): seeded from enricher-ai-extension
/// country ids at branch provisioning + worker sync. System-wide (not tenant-scoped);
/// no country management UI in tms. DefaultTimeZoneId is the seeded IANA default used
/// when a branch record carries no timezone of its own.
/// </summary>
public class Country : EntityAudit
{
    /// <summary>Enricher-ai-extension country id.</summary>
    public int Id { get; set; }

    [StringLength(2)]
    public string Code { get; set; } = null!;

    [StringLength(100)]
    public string Name { get; set; } = null!;

    [StringLength(50)]
    public string DefaultTimeZoneId { get; set; } = null!;

    [StringLength(3)]
    public string CurrencyCode { get; set; } = null!;

    /// <summary>Distance/economy unit convention for the country (e.g. "km").</summary>
    [StringLength(20)]
    public string MetricUnit { get; set; } = "km";
}
