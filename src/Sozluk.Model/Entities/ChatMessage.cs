using Sozluk.Core.Entities;

namespace Sozluk.Model.Entities;

/// <summary>Sağ alttaki canlı sohbet panelinin genel odasına yazılan mesaj.</summary>
public class ChatMessage : BaseEntity, ISoftDeletable, IEditable
{
    public const int MaxLength = 1000;

    public int AuthorId { get; set; }
    public Author? Author { get; set; }

    public string Body { get; set; } = "";

    public DateTime? UpdatedAt { get; set; }

    public bool IsDeleted { get; set; }
}
