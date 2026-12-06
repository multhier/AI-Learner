using NvhRealty.Model.Entities;

namespace NvhRealty.Bll.Models;

public enum InboxKind { Message, Application, Alert }

public sealed class Inbox
{
    public IReadOnlyList<ContactMessage> Messages { get; init; } = Array.Empty<ContactMessage>();
    public IReadOnlyList<CareerApplication> Applications { get; init; } = Array.Empty<CareerApplication>();
    public IReadOnlyList<SearchAlert> Alerts { get; init; } = Array.Empty<SearchAlert>();
}
