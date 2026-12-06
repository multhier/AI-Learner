using Sozluk.Core.Entities;

namespace Sozluk.Model.Entities;

/// <summary>Başlık. Entry'ler başlık altında toplanır.</summary>
public class Topic : BaseEntity
{
    public string Title { get; set; } = "";

    public string Slug { get; set; } = "";

    public int CreatedById { get; set; }
    public Author? CreatedBy { get; set; }

    /// <summary>Gündem sıralaması için son entry zamanı.</summary>
    public DateTime LastEntryAt { get; set; } = DateTime.UtcNow;

    /// <summary>Silinmemiş entry sayısı (denormalize, hızlı listeleme için).</summary>
    public int EntryCount { get; set; }

    public bool IsLocked { get; set; }

    public ICollection<Entry> Entries { get; set; } = new List<Entry>();

    public void EntryAdded(DateTime at)
    {
        EntryCount++;
        LastEntryAt = at;
    }

    public void EntryRemoved() => EntryCount = Math.Max(0, EntryCount - 1);
}
