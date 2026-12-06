namespace Sozluk.Core.Entities;

/// <summary>Kimliği olan her domain nesnesinin ortak sözleşmesi.</summary>
public interface IEntity
{
    int Id { get; set; }
}
