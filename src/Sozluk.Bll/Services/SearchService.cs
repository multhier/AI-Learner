using Sozluk.Bll.Abstractions;
using Sozluk.Bll.Abstractions.Services;
using Sozluk.Bll.Common;
using Sozluk.Bll.Dtos;
using Sozluk.Bll.Enums;

namespace Sozluk.Bll.Services;

/// <summary>
/// Arama kutusu: "başlık" tam eşleşirse başlığa, "@nick" yazara, "#123" entry'ye yönlendirir;
/// aksi halde içeren başlıkları listeler.
/// </summary>
public sealed class SearchService(ISozlukUnitOfWork uow, ISlugGenerator slugs) : ISearchService
{
    private static readonly IReadOnlyList<TopicSummaryDto> None = Array.Empty<TopicSummaryDto>();

    public async Task<SearchOutcomeDto> SearchAsync(string? query, bool listOnly, int? viewerId, CancellationToken ct = default)
    {
        var term = slugs.NormalizeTitle(query);
        if (term.Length == 0) return new SearchOutcomeDto(SearchOutcomeKind.Empty, "", null, null, None, false);

        if (!listOnly)
        {
            var exact = await uow.Topics.GetByTitleAsync(term, ct);
            if (exact != null)
                return new SearchOutcomeDto(SearchOutcomeKind.Topic, term, exact.Slug, exact.Id, None, false);

            if (term.StartsWith('@') && await uow.Authors.GetByNickAsync(term[1..], ct) is { } author)
                return new SearchOutcomeDto(SearchOutcomeKind.Author, term, author.Nick, author.Id, None, false);

            if (term.StartsWith('#') && int.TryParse(term[1..], out var entryId))
                return new SearchOutcomeDto(SearchOutcomeKind.Entry, term, null, entryId, None, false);
        }

        var topics = await uow.Topics.SearchAsync(term, PageSizes.Search, ct);
        var canCreate = viewerId != null && await uow.Topics.GetByTitleAsync(term, ct) == null;
        return new SearchOutcomeDto(SearchOutcomeKind.List, term, null, null, topics, canCreate);
    }
}
