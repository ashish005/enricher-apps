# Project Layout

- Frontend: `/Users/apple/Projects/github/enrator/frontend/cavu/src/portals`
- Backend: `/Users/apple/Projects/github/enrator/enricher-apps/enricher-apps/src/apps`

# Conventions

- **Lookups**: Follow edu pattern — per-org cached via IDistributedCache with 30-min TTL, org-scoped cache keys (`{prefix}:{type}:{orgId}`). Use org+branch-scoped keys (`{prefix}:{type}:{orgId}:{branchId}`) for entities inheriting OrgBranchEntityAudit. Always filter `IsActive && !IsDeleted` in lookup queries. `!IsDeleted` is applied globally via CoreDbContext query filter; `IsActive` must be filtered explicitly in each query. Use `Shared.BAL.Services.CachedLookupService` as the abstract base for new lookup services (provides `GetCachedListAsync`, `GetCachedBranchListAsync`, `GetCachedDictionaryAsync`, `GetCachedBranchDictionaryAsync`, `ClearCache`).
- **Soft-delete**: Global query filter in CoreDbContext applies `!IsDeleted` automatically for all OrgEntityAudit/OrgBranchEntityAudit entities. Individual queries don't need explicit `!IsDeleted` filters (but including them is harmless).
- **Branch vs Org scoping**: Transactional entities → OrgBranchEntityAudit; master/config/directory entities → OrgEntityAudit.
- **Accounting**: Managed in enricher-ai-extension; RMS/edu store only external refs (ExternalVoucherRef, ExternalInvoiceId, ExternalPaymentRef).
- **Audit (OrgUnitId/OrgBranchId)**: Set automatically by AuditInterceptor on SaveChanges. Never manually assign `OrgUnitId`/`OrgBranchId` in service code. For system-context seeders, call `tenantContext.SetSystemForTenantContext(orgId, branchId, RoboUser.UserId)` before inserting so the interceptor populates them. Never insert empty GUIDs.
- **Locked entities**: `BaseEntityAudit.IsLocked` flag freezes an entity (not editable unless unlocked). Set `IsLocked = true` for finalized/approved records. Check `IsLocked` before allowing updates.
- **Seeding**: Use catalog-based pattern (ICatalogSeeder) following tms baseline. Org catalogs, OrgBranch catalogs, Country catalogs, Demo catalogs seeded separately. No SaveChangesAsync inside individual seeders — caller commits atomically. Use `BulkUpsertHelper` (Shared.BAL) for bulk insert/update and collection merge (add/update/soft-delete). Always use `Code` (not Name) for entity comparison in seeders.
- **Access**: Restrict to `/Users/apple/Projects/github/enrator/` folders only.
