using Microsoft.EntityFrameworkCore;
using Shared.Infra.Persistence.DbContext;
using TMS.DomainEntities;
using TMS.Enums;

namespace TMS.BAL.Services;

/// <summary>
/// Rental entities carry a polymorphic <c>RenterId</c> (Rider or Customer id).
/// Resolves the notification recipient kind by checking which directory the id
/// belongs to — Rider first, Customer otherwise.
/// </summary>
internal static class RenterRecipient
{
    public static async Task<RecipientKind> KindAsync(IAppDbContext db, Guid renterId, CancellationToken ct)
        => await db.Set<Rider>().AnyAsync(r => r.Id == renterId && !r.IsDeleted, ct)
            ? RecipientKind.Rider
            : RecipientKind.Customer;
}
