namespace NvhRealty.Core.Entities;

/// <summary>Kimliği (Id) olan her varlığın uyduğu en temel sözleşme.</summary>
public interface IEntity<TKey>
{
    TKey Id { get; set; }
}

/// <summary>int anahtarlı varlıklar için kısayol.</summary>
public interface IEntity : IEntity<int>
{
}
