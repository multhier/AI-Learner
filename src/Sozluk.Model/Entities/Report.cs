using Sozluk.Core.Entities;

namespace Sozluk.Model.Entities;

/// <summary>Bir entry hakkında moderasyona yapılan şikayet.</summary>
public class Report : BaseEntity
{
    public const int MaxReasonLength = 500;

    public int EntryId { get; set; }
    public Entry? Entry { get; set; }

    public int ReporterId { get; set; }
    public Author? Reporter { get; set; }

    public string Reason { get; set; } = "";

    public bool IsResolved { get; set; }
}
