using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using NvhRealty.Core.Abstractions;
using NvhRealty.Core.Entities;

namespace NvhRealty.Dal.Interceptors;

/// <summary>
/// Kaydetmeden hemen önce <see cref="IHasTimestamps"/> alanlarını doldurur.
/// Formdan gelen (detached) bir varlık güncellendiğinde CreatedAt'in sıfırlanmasını da engeller.
/// Tek sorumluluk: zaman damgası. Repository'ler ve servisler bununla uğraşmaz.
/// </summary>
public sealed class TimestampInterceptor : SaveChangesInterceptor
{
    private readonly IDateTimeProvider _clock;
    public TimestampInterceptor(IDateTimeProvider clock) => _clock = clock;

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Apply(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        Apply(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void Apply(DbContext? context)
    {
        if (context is null) return;
        var now = _clock.UtcNow;
        foreach (var entry in context.ChangeTracker.Entries<IHasTimestamps>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (entry.Entity.CreatedAt == default) entry.Entity.CreatedAt = now;
                    break;
                case EntityState.Modified:
                    entry.Property(x => x.CreatedAt).IsModified = false;
                    entry.Entity.UpdatedAt = now;
                    break;
            }
        }
    }
}
