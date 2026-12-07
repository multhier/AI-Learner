namespace WebKoy.Core.Entities;

/// <summary>Kimliği (birincil anahtarı) olan her domain nesnesinin ortak sözleşmesi.</summary>
public interface IEntity<TKey>
{
    TKey Id { get; set; }
}
