using Shared.Core;

namespace Edu.BAL.Services;

public interface IEduMasterSeeder
{
    Task SeedOrgAsync(Guid orgUnitId, CancellationToken ct = default);
}
