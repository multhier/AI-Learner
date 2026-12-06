using NvhRealty.Bll.Models;
using NvhRealty.Bll.Services.Interfaces;
using NvhRealty.Bll.UnitOfWork;
using NvhRealty.Core.Results;
using NvhRealty.Model.Entities;
using NvhRealty.Model.Enums;

namespace NvhRealty.Bll.Services;

public sealed class InquiryService : IInquiryService
{
    private const int MaxQueryStringLength = 2000;
    private readonly IAppUnitOfWork _uow;
    public InquiryService(IAppUnitOfWork uow) => _uow = uow;

    public async Task<OperationResult> SubmitContactAsync(ContactRequest r, CancellationToken ct = default)
    {
        // Yalnızca gerçekten var olan danışman / ilan kayıtlarına bağla
        int? agentId = r.AgentId is int a && await _uow.Agents.AnyAsync(x => x.Id == a, ct) ? a : null;
        int? listingId = r.ListingId is int l && await _uow.Listings.AnyAsync(x => x.Id == l, ct) ? l : null;

        await _uow.ContactMessages.AddAsync(new ContactMessage
        {
            Type = listingId != null ? MessageType.ListingInquiry : agentId != null ? MessageType.AgentContact : MessageType.Contact,
            Name = r.Name.Trim(),
            Email = r.Email.Trim(),
            Phone = r.Phone,
            Message = r.Message,
            AgentId = agentId,
            ListingId = listingId
        }, ct);
        await _uow.SaveChangesAsync(ct);
        return OperationResult.Success();
    }

    public async Task<OperationResult> SubmitOwnerAsync(OwnerRequest r, CancellationToken ct = default)
    {
        await _uow.ContactMessages.AddAsync(new ContactMessage
        {
            Type = MessageType.ListWithUs,
            Name = r.Name.Trim(),
            Email = r.Email.Trim(),
            Phone = r.Phone,
            PropertyAddress = r.PropertyAddress,
            Message = $"[{(r.ListingType == ListingType.Sale ? "Satış" : "Kiralama")}] {r.Message}"
        }, ct);
        await _uow.SaveChangesAsync(ct);
        return OperationResult.Success();
    }

    public async Task<OperationResult> SubmitCareerAsync(CareerRequest r, CancellationToken ct = default)
    {
        await _uow.Repository<CareerApplication>().AddAsync(new CareerApplication
        {
            FirstName = r.FirstName.Trim(),
            LastName = r.LastName.Trim(),
            Email = r.Email.Trim(),
            Phone = r.Phone,
            LicenseStatus = r.LicenseStatus,
            Message = r.Message
        }, ct);
        await _uow.SaveChangesAsync(ct);
        return OperationResult.Success();
    }

    public async Task<OperationResult> CreateAlertAsync(string email, string queryString, string? userId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(email)) return OperationResult.Failure("E-posta zorunludur.");
        if (!queryString.StartsWith('/') || queryString.StartsWith("//")) return OperationResult.Failure("Geçersiz arama adresi.");

        await _uow.Repository<SearchAlert>().AddAsync(new SearchAlert
        {
            Email = email.Trim(),
            QueryString = queryString.Length > MaxQueryStringLength ? queryString[..MaxQueryStringLength] : queryString,
            UserId = userId
        }, ct);
        await _uow.SaveChangesAsync(ct);
        return OperationResult.Success();
    }

    public async Task<Inbox> GetInboxAsync(int take = 200, CancellationToken ct = default)
    {
        var apps = await _uow.Repository<CareerApplication>().GetAllAsync(ct);
        var alerts = await _uow.Repository<SearchAlert>().GetAllAsync(ct);
        return new Inbox
        {
            Messages = await _uow.ContactMessages.GetLatestWithRelationsAsync(take, ct),
            Applications = apps.OrderByDescending(a => a.CreatedAt).Take(take).ToList(),
            Alerts = alerts.OrderByDescending(a => a.CreatedAt).Take(take).ToList()
        };
    }

    public async Task<OperationResult> ToggleReadAsync(InboxKind kind, int id, CancellationToken ct = default)
    {
        switch (kind)
        {
            case InboxKind.Message when await _uow.ContactMessages.GetByIdAsync(id, ct) is { } m:
                m.IsRead = !m.IsRead;
                break;
            case InboxKind.Application when await _uow.Repository<CareerApplication>().GetByIdAsync(id, ct) is { } a:
                a.IsRead = !a.IsRead;
                break;
            default:
                return OperationResult.Failure("Kayıt bulunamadı.");
        }
        await _uow.SaveChangesAsync(ct);
        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteAsync(InboxKind kind, int id, CancellationToken ct = default)
    {
        switch (kind)
        {
            case InboxKind.Message when await _uow.ContactMessages.GetByIdAsync(id, ct) is { } m:
                _uow.ContactMessages.Remove(m);
                break;
            case InboxKind.Application when await _uow.Repository<CareerApplication>().GetByIdAsync(id, ct) is { } a:
                _uow.Repository<CareerApplication>().Remove(a);
                break;
            case InboxKind.Alert when await _uow.Repository<SearchAlert>().GetByIdAsync(id, ct) is { } s:
                _uow.Repository<SearchAlert>().Remove(s);
                break;
            default:
                return OperationResult.Failure("Kayıt bulunamadı.");
        }
        await _uow.SaveChangesAsync(ct);
        return OperationResult.Success();
    }
}
