namespace WebKoy.Core.Entities;

/// <summary>Tekil anahtarlı entity'ler için temel sınıf; oluşturulma zamanını da taşır.</summary>
public abstract class BaseEntity<TKey> : IEntity<TKey>
{
    public TKey Id { get; set; } = default!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
