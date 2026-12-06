using NvhRealty.Model.Entities;

namespace NvhRealty.Bll.Models;

public sealed class DashboardStats
{
    public int ActiveSales { get; init; }
    public int ActiveRentals { get; init; }
    public int Agents { get; init; }
    public int UnreadMessages { get; init; }
    public int UnreadApplications { get; init; }
    public int PendingTestimonials { get; init; }
    public int Alerts { get; init; }
    public int OpenChats { get; init; }
    public IReadOnlyList<ContactMessage> LatestMessages { get; init; } = Array.Empty<ContactMessage>();
}
