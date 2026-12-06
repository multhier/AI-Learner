namespace NvhRealty.Bll.Services.Interfaces;

/// <summary>Başlıktan URL'ye uygun kısa ad üretir ("Co-op Kurulu" → "co-op-kurulu").</summary>
public interface ISlugGenerator
{
    string Generate(string text);
}
