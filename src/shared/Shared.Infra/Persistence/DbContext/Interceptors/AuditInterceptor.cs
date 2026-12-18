using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using DbCtx = Microsoft.EntityFrameworkCore.DbContext;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Shared.Core;

namespace Shared.Infra.Persistence.DbContext.Interceptors;

public sealed class AuditInterceptor(ITenantContext tenantContext) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        SetAuditFields(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        SetAuditFields(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void SetAuditFields(DbCtx? context)
    {
        if (context == null) return;
        var now = DateTimeOffset.UtcNow;
        var userId = tenantContext.UserId;
        var orgId = tenantContext.OrgId;
        var orgBranchId = tenantContext.OrgBranchId;

        foreach (var entry in context.ChangeTracker.Entries())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    SetCreatedAuditFields(entry, now, userId);
                    SetOrgFieldsOnAdd(entry, orgId, orgBranchId);
                    break;

                case EntityState.Modified:
                    if (entry.Entity is EntityAudit entityAudit)
                    {
                        entityAudit.ModifiedDate = now;
                        entityAudit.ModifiedBy = userId;
                    }
                    ProtectOriginalAuditFields(entry);
                    break;
            }
        }
    }

    private static void SetCreatedAuditFields(EntityEntry entry, DateTimeOffset now, Guid userId)
    {
        if (entry.Entity is BaseEntityAudit baseAudit)
        {
            baseAudit.CreatedDate = now;
            baseAudit.CreatedBy = userId;
        }
    }

    private void SetOrgFieldsOnAdd(EntityEntry entry, Guid? orgId, Guid? orgBranchId)
    {
        // OrgUnitId for OrgEntityAudit types
        if (entry.Entity is OrgEntityAudit orgAudit)
        {
            if (orgId is not null && orgId != Guid.Empty)
                orgAudit.OrgUnitId = orgId.Value;
            else if (orgAudit.OrgUnitId == Guid.Empty)
                throw new InvalidOperationException($"OrgId cannot be empty when creating {entry.Entity.GetType().Name}.");
        }
        // OrgBranchId for OrgBranchEntityAudit types
        if (entry.Entity is OrgBranchEntityAudit orgBranchAudit)
        {
            if (orgBranchId is not null && orgBranchId != Guid.Empty)
                orgBranchAudit.OrgBranchId = orgBranchId.Value;
            else if (orgBranchAudit.OrgBranchId == Guid.Empty)
                throw new InvalidOperationException($"OrgBranchId cannot be empty when creating {entry.Entity.GetType().Name}.");
        }
    }

    private static void ProtectOriginalAuditFields(EntityEntry entry)
    {
        if (entry.Entity is BaseEntityAudit baseEntityAudit)
        {
            entry.Property(nameof(BaseEntityAudit.CreatedDate)).IsModified = false;
            entry.Property(nameof(BaseEntityAudit.CreatedBy)).IsModified = false;
        }
        if (entry.Entity is OrgBranchEntityAudit orgBranchEntityAudit)
            entry.Property(nameof(OrgBranchEntityAudit.OrgBranchId)).IsModified = false;
        if (entry.Entity is OrgEntityAudit orgEntityAudit)
            entry.Property(nameof(OrgEntityAudit.OrgUnitId)).IsModified = false;
    }
}
