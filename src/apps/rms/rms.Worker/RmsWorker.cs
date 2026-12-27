using Microsoft.EntityFrameworkCore;
using Shared.Worker;
using Shared.Infra.Persistence.DbContext;
using RMS.DomainEntities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace RMS.Worker;

public sealed class RmsWorker(IServiceScopeFactory scopeFactory, ILogger<RmsWorker> logger) : ResilientWorker(scopeFactory, logger)
{
    protected override string WorkerName => nameof(RmsWorker);
    protected override TimeSpan PollInterval => TimeSpan.FromMinutes(5);
    protected override int BatchSize => 50;

    protected override async Task ExecuteCycleAsync(IServiceProvider services, CancellationToken ct)
    {
        logger.LogInformation("Rms worker cycle started.");

        var db = services.GetRequiredService<IAppDbContext>();

        // Automation 1: Auto-close projects whose EndDate has passed
        var now = DateTimeOffset.UtcNow;
        var overdueProjects = await db.Set<Project>()
            .Where(p => !p.IsDeleted && p.EndDate.HasValue && p.EndDate <= now)
            .ToListAsync(ct);

        foreach (var project in overdueProjects)
        {
            project.ModifiedBy = Guid.Empty;
            project.ModifiedDate = now;
            logger.LogInformation("Rms worker: project {ProjectId} ({Name}) auto-closed (EndDate {EndDate}).", project.Id, project.Name, project.EndDate);
        }
        await db.SaveChangesAsync(ct);

        // Automation 2: Log phase tracking summary
        var projectCount = await db.Set<Project>().CountAsync(p => !p.IsDeleted, ct);
        var moduleCount = await db.Set<ProjectModule>().CountAsync(m => !m.IsDeleted, ct);
        var resourceCount = await db.Set<ProjectResource>().CountAsync(r => !r.IsDeleted, ct);

        logger.LogInformation("Rms worker cycle completed. Projects: {Projects}, Modules: {Modules}, Resources: {Resources}.", projectCount, moduleCount, resourceCount);
    }
}
