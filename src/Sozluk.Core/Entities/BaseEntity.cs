namespace Sozluk.Core.Entities;

/// <summary>Tüm entity'lerin ortak alanları: kimlik ve oluşturulma zamanı.</summary>
public abstract class BaseEntity : IEntity
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
