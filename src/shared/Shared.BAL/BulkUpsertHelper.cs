using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Shared.Core;
using Shared.Infra.Persistence.DbContext;

namespace Shared.BAL.Services;

/// <summary>
/// Helper for bulk insert/update (upsert) operations against an IAppDbContext.
/// Simplifies catalog seeding by handling existence checks and SaveChanges in one call.
/// </summary>
public static class BulkUpsertHelper
{
    /// <summary>
    /// Bulk inserts entities that don't already exist (by key). Skips duplicates.
    /// Calls SaveChangesAsync once at the end.
    /// </summary>
    public static async Task BulkInsertIfNotExistsAsync<T, TKey>(
        this IAppDbContext db,
        IEnumerable<T> entities,
        Func<T, TKey> keySelector,
        Func<TKey, Expression<Func<T, bool>>> existsPredicateFactory,
        CancellationToken ct = default) where T : class
    {
        var set = db.Set<T>();
        foreach (var entity in entities)
        {
            var key = keySelector(entity);
            var exists = await set.AnyAsync(existsPredicateFactory(key), ct);
            if (!exists)
                set.Add(entity);
        }
        await db.SaveChangesAsync(ct);
    }

    /// <summary>
    /// Upserts a collection of entities. For each entity, checks existence by the key selector;
    /// if exists, updates via the update action; otherwise adds the entity.
    /// Calls SaveChangesAsync once at the end.
    /// </summary>
    public static async Task UpsertAsync<T, TKey>(
        this IAppDbContext db,
        IEnumerable<T> entities,
        Func<T, TKey> keySelector,
        Func<TKey, Expression<Func<T, bool>>> existsPredicateFactory,
        Action<T, T>? updateAction = null,
        CancellationToken ct = default) where T : class
    {
        var set = db.Set<T>();
        foreach (var entity in entities)
        {
            var key = keySelector(entity);
            var existing = await set.FirstOrDefaultAsync(existsPredicateFactory(key), ct);
            if (existing is not null)
            {
                if (updateAction is not null)
                    updateAction(existing, entity);
            }
            else
            {
                set.Add(entity);
            }
        }
        await db.SaveChangesAsync(ct);
    }

    /// <summary>
    /// Merges an update collection into a model collection.
    /// - New items (not in model) are created via addCallback and added to the collection.
    /// - Existing items are updated via updateCallback.
    /// - Items in model but not in update are soft-deleted via deleteCallback.
    /// </summary>
    public static void MergeGraph<TModel, TUpdate, TId>(
        ICollection<TModel> modelCollection,
        ICollection<TUpdate> updateCollection,
        Func<TModel, TId> modelId,
        Func<TUpdate, TId> updateId,
        Action<TModel, TUpdate> addCallback,
        Action<TModel, TUpdate> updateCallback,
        Action<TModel> deleteCallback)
        where TModel : class
        where TId : notnull
    {
        var modelDict = modelCollection.ToDictionary(modelId);

        // Add or update entities from the updateCollection
        foreach (var updateEntity in updateCollection)
        {
            var updateEntityId = updateId(updateEntity);

            if (updateEntityId is null || !modelDict.ContainsKey(updateEntityId))
            {
                var modelEntity = Activator.CreateInstance<TModel>()!;
                addCallback(modelEntity, updateEntity);
                modelCollection.Add(modelEntity);
            }
            else
            {
                var modelEntity = modelDict[updateEntityId];
                updateCallback(modelEntity, updateEntity);
            }
        }

        // Handle deletions: entities in model but not in update are soft-deleted
        var toDelete = modelCollection
            .Where(m => !updateCollection.Any(u => EqualityComparer<TId>.Default.Equals(updateId(u), modelId(m))))
            .ToList();

        foreach (var modelEntity in toDelete)
        {
            deleteCallback(modelEntity);
            if (modelEntity is BaseEntityAudit deletable)
                deletable.IsDeleted = true;
        }
    }
}
