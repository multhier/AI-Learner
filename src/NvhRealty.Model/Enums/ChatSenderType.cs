using System.ComponentModel.DataAnnotations;

namespace NvhRealty.Model.Enums;

/// <summary>Canlı sohbette mesajı kimin gönderdiği.</summary>
public enum ChatSenderType
{
    [Display(Name = "Ziyaretçi")] Visitor = 1,
    [Display(Name = "Danışman")] Staff = 2
}
