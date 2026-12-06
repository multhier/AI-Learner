using NvhRealty.Bll.Models;
using NvhRealty.Core.Results;

namespace NvhRealty.Bll.Services.Interfaces;

/// <summary>Formlardan gelen talepler ve yönetim panelindeki gelen kutusu.</summary>
public interface IInquiryService
{
    Task<OperationResult> SubmitContactAsync(ContactRequest request, CancellationToken ct = default);
    Task<OperationResult> SubmitOwnerAsync(OwnerRequest request, CancellationToken ct = default);
    Task<OperationResult> SubmitCareerAsync(CareerRequest request, CancellationToken ct = default);
    Task<OperationResult> CreateAlertAsync(string email, string queryString, string? userId, CancellationToken ct = default);

    Task<Inbox> GetInboxAsync(int take = 200, CancellationToken ct = default);
    Task<OperationResult> ToggleReadAsync(InboxKind kind, int id, CancellationToken ct = default);
    Task<OperationResult> DeleteAsync(InboxKind kind, int id, CancellationToken ct = default);
}
