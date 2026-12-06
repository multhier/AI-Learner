namespace NvhRealty.Core.Abstractions;

/// <summary>Şimdiki zaman. Doğrudan DateTime.UtcNow yerine bu kullanılır, testlerde sabitlenebilir.</summary>
public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}

public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
