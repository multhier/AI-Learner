using NvhRealty.Bll.Models;
using NvhRealty.Bll.Services.Interfaces;
using NvhRealty.Bll.UnitOfWork;
using NvhRealty.Model.Entities;
using NvhRealty.Model.Enums;

namespace NvhRealty.Bll.Services;

public sealed class DashboardService : IDashboardService
{
    private readonly IAppUnitOfWork _uow;
    public DashboardService(IAppUnitOfWork uow) => _uow = uow;

    public async Task<DashboardStats> GetStatsAsync(CancellationToken ct = default) => new()
    {
        ActiveSales = await _uow.Listings.CountAsync(l => l.ListingType == ListingType.Sale && l.Status == ListingStatus.Active, ct),
        ActiveRentals = await _uow.Listings.CountAsync(l => l.ListingType == ListingType.Rental && l.Status == ListingStatus.Active, ct),
        Agents = await _uow.Agents.CountAsync(a => a.IsActive, ct),
        UnreadMessages = await _uow.ContactMessages.CountAsync(m => !m.IsRead, ct),
        UnreadApplications = await _uow.Repository<CareerApplication>().CountAsync(a => !a.IsRead, ct),
        PendingTestimonials = await _uow.Testimonials.CountAsync(t => !t.IsApproved, ct),
        Alerts = await _uow.Repository<SearchAlert>().CountAsync(null, ct),
        OpenChats = await _uow.ChatConversations.CountAsync(c => !c.IsClosed, ct),
        LatestMessages = await _uow.ContactMessages.GetLatestWithRelationsAsync(8, ct)
    };
}
