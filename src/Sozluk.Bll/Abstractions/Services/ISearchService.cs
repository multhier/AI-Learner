using Sozluk.Bll.Dtos;

namespace Sozluk.Bll.Abstractions.Services;

public interface ISearchService
{
    /// <param name="listOnly">true ise tam eşleşmeye yönlendirmeden listeler.</param>
    Task<SearchOutcomeDto> SearchAsync(string? query, bool listOnly, int? viewerId, CancellationToken ct = default);
}
