using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.Infra;
using TMS.Infra.Persistence;

namespace TMS.Api.Controllers;

public sealed record LocationDto(
    int Id, string Name, string Address, string City, string? Phone, string? Email,
    double? Latitude, double? Longitude, Guid OrgBranchId, double? DistanceKm);

/// <summary>
/// Public pickup-location discovery for rider registration (location-first flow):
/// no authentication, active locations only, nearest-first when GPS is supplied.
/// Tenant filters are bypassed via system context for this read-only discovery;
/// riders still only ever register within their token's org.
/// </summary>
[ApiController]
[AllowAnonymous]
[Route("api/locations")]
public class LocationsController(AppDbContext db, ITenantContext tenant) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<LocationDto>>> Get(
        [FromQuery] double? lat, [FromQuery] double? lon, CancellationToken ct)
    {
        List<LocationDto> locations;
        try
        {
            tenant.Clear();
            tenant.SetSystemContext();
            var rows = await db.ServiceLocations.AsNoTracking()
                .Where(l => l.IsActive && !l.IsDeleted)
                .ToListAsync(ct);
            locations = rows.Select(l => new LocationDto(
                l.Id, l.Name, l.Address, l.City, l.Phone, l.Email, l.Latitude, l.Longitude, l.OrgBranchId,
                lat is not null && lon is not null && l.Latitude is not null && l.Longitude is not null
                    ? HaversineKm(lat.Value, lon.Value, l.Latitude.Value, l.Longitude.Value)
                    : null)).ToList();
        }
        finally
        {
            tenant.Clear();
        }

        locations.Sort((a, b) =>
        {
            if (a.DistanceKm is null && b.DistanceKm is null) return string.Compare(a.Name, b.Name, StringComparison.Ordinal);
            if (a.DistanceKm is null) return 1;
            if (b.DistanceKm is null) return -1;
            return a.DistanceKm.Value.CompareTo(b.DistanceKm.Value);
        });
        return Ok(locations);
    }

    private static double HaversineKm(double lat1, double lon1, double lat2, double lon2)
    {
        const double earthRadiusKm = 6371d;
        static double Rad(double deg) => deg * Math.PI / 180d;
        var dLat = Rad(lat2 - lat1);
        var dLon = Rad(lon2 - lon1);
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
            + Math.Cos(Rad(lat1)) * Math.Cos(Rad(lat2)) * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        return 2 * earthRadiusKm * Math.Asin(Math.Sqrt(a));
    }
}
