using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using LibrayAPI.Models;

namespace LibrayAPI.Data.Interceptors;

public class AuditInterceptor : SaveChangesInterceptor
{
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        var dbContext = eventData.Context;

        if (dbContext == null)
            return await base.SavingChangesAsync(eventData, result, cancellationToken);

        var auditEntries = new List<AuditLog>();

        // Iterate through all tracked entities
        foreach (var entry in dbContext.ChangeTracker.Entries())
        {
            // Only log for Added, Modified, or Deleted states
            if (entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            {
                var auditLog = new AuditLog
                {
                    EntityName = entry.Entity.GetType().Name,
                    Action = entry.State.ToString(),
                    OccurredAt = DateTime.UtcNow
                };

                auditEntries.Add(auditLog);
            }
        }

        // If we have audit entries, add them to the context before saving
        if (auditEntries.Count > 0)
        {
            dbContext.Set<AuditLog>().AddRange(auditEntries);
        }

        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}
