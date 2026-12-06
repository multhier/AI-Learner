using Sozluk.Core.Entities;

namespace Sozluk.Model.Entities;

/// <summary>İki yazar arasındaki özel mesaj. Gönderen düzenleyebilir.</summary>
public class Message : BaseEntity, ISoftDeletable, IEditable
{
    public const int MaxLength = 5000;

    public int SenderId { get; set; }
    public Author? Sender { get; set; }

    public int ReceiverId { get; set; }
    public Author? Receiver { get; set; }

    public string Body { get; set; } = "";

    public bool IsRead { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsDeleted { get; set; }
}
