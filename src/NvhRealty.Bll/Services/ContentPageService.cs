using NvhRealty.Bll.Services.Interfaces;
using NvhRealty.Bll.UnitOfWork;
using NvhRealty.Core.Results;
using NvhRealty.Model.Entities;

namespace NvhRealty.Bll.Services;

public sealed class ContentPageService : IContentPageService
{
    private readonly IAppUnitOfWork _uow;
    private readonly ISlugGenerator _slugs;

    public ContentPageService(IAppUnitOfWork uow, ISlugGenerator slugs)
    {
        _uow = uow;
        _slugs = slugs;
    }

    public Task<ContentPage?> GetBySlugAsync(string slug, CancellationToken ct = default) =>
        _uow.Repository<ContentPage>().FirstOrDefaultAsync(p => p.Slug == slug, ct);

    public async Task<IReadOnlyList<ContentPage>> GetAllAsync(CancellationToken ct = default) =>
        (await _uow.Repository<ContentPage>().GetAllAsync(ct)).OrderBy(p => p.Slug).ToList();

    public Task<ContentPage?> GetByIdAsync(int id, CancellationToken ct = default) => _uow.Repository<ContentPage>().GetByIdAsync(id, ct);

    public async Task<OperationResult<int>> SaveAsync(ContentPage page, CancellationToken ct = default)
    {
        var repo = _uow.Repository<ContentPage>();
        page.Slug = _slugs.Generate(page.Slug);
        if (await repo.AnyAsync(p => p.Slug == page.Slug && p.Id != page.Id, ct))
            return OperationResult<int>.Failure("Bu kısa ad kullanılıyor.");

        if (page.Id == 0) await repo.AddAsync(page, ct);
        else if (await repo.AnyAsync(p => p.Id == page.Id, ct)) repo.Update(page);
        else return OperationResult<int>.Failure("Sayfa bulunamadı.");

        await _uow.SaveChangesAsync(ct);
        return OperationResult<int>.Success(page.Id);
    }

    public async Task<OperationResult> DeleteAsync(int id, CancellationToken ct = default)
    {
        var repo = _uow.Repository<ContentPage>();
        var page = await repo.GetByIdAsync(id, ct);
        if (page is null) return OperationResult.Failure("Sayfa bulunamadı.");
        repo.Remove(page);
        await _uow.SaveChangesAsync(ct);
        return OperationResult.Success();
    }
}
