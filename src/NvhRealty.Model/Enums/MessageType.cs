using System.ComponentModel.DataAnnotations;

namespace NvhRealty.Model.Enums;

/// <summary>Sitedeki formlardan gelen mesajın türü.</summary>
public enum MessageType
{
    [Display(Name = "İletişim Formu")] Contact = 1,
    [Display(Name = "Danışmana Mesaj")] AgentContact = 2,
    [Display(Name = "İlan Hakkında Bilgi")] ListingInquiry = 3,
    [Display(Name = "Mülkünü Listele")] ListWithUs = 4
}
