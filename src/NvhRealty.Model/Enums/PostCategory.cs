using System.ComponentModel.DataAnnotations;

namespace NvhRealty.Model.Enums;

/// <summary>Yazının bölümü.</summary>
public enum PostCategory
{
    [Display(Name = "Faydalı İpuçları (Blog)")] Blog = 1,
    [Display(Name = "Son Haberler")] News = 2
}
