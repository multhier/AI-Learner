namespace NvhRealty.Core.Entities;

/// <summary>Tüm domain varlıklarının türediği soyut temel sınıf.</summary>
public abstract class BaseEntity : IEntity
{
    public int Id { get; set; }
}
