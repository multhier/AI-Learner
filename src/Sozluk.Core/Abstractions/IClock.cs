namespace Sozluk.Core.Abstractions;

/// <summary>Zaman kaynağı soyutlaması (test edilebilirlik için DateTime.UtcNow yerine).</summary>
public interface IClock
{
    DateTime UtcNow { get; }
}
