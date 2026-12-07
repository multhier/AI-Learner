using WebKoy.Model.Entities;

namespace WebKoy.Bll.Services.Interfaces;

public interface ITagService
{
    /// <summary>Sitenin etiketlerini verilen metne göre değiştirir (kaydetmez; çağıran Unit of Work'ü kaydeder).</summary>
    Task ReplaceTagsAsync(Site site, string? tagInput);
}
