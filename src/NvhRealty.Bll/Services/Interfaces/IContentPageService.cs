using NvhRealty.Core.Results;
using NvhRealty.Model.Entities;

namespace NvhRealty.Bll.Services.Interfaces;

public interface IContentPageService
{
    Task<ContentPage?> GetBySlugAsync(string slug, CancellationToken ct = default);
    Task<IReadOnlyList<ContentPage>> GetAllAsync(CancellationToken ct = default);
    Task<ContentPage?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<OperationResult<int>> SaveAsync(ContentPage page, CancellationToken ct = default);
    Task<OperationResult> DeleteAsync(int id, CancellationToken ct = default);
}
