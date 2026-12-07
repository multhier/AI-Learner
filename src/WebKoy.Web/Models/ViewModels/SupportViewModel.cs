using WebKoy.Bll.Dtos;

namespace WebKoy.Web.Models.ViewModels;

/// <summary>Yönetici destek ekranı: sol tarafta konuşmalar, sağda seçili konuşma.</summary>
public class SupportViewModel
{
    public IReadOnlyList<ConversationSummaryDto> Conversations { get; set; } = [];
    public ChatThreadDto? Selected { get; set; }
}
