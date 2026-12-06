using Sozluk.Core.Abstractions;

namespace Sozluk.Bll.Common;

public sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
