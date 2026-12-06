using Sozluk.Bll.Enums;

namespace Sozluk.Bll.Dtos;

/// <summary>Arama kutusunun sonucu: doğrudan bir hedefe git ya da liste göster.</summary>
public sealed record SearchOutcomeDto(
    SearchOutcomeKind Kind, string Query, string? TargetSlug, int? TargetId,
    IReadOnlyList<TopicSummaryDto> Topics, bool CanCreate);
