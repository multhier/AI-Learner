namespace NvhRealty.Core.Entities;

/// <summary>
/// Oluşturulma ve güncellenme zamanı tutan varlıklar. Değerleri Unit of Work kaydederken otomatik doldurur.
/// </summary>
public interface IHasTimestamps
{
    DateTime CreatedAt { get; set; }
    DateTime? UpdatedAt { get; set; }
}
