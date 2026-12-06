namespace Sozluk.Bll.Common;

/// <summary>Metin girdileri için ortak doğrulama kuralları.</summary>
internal static class TextRules
{
    public static string? ValidateLength(string? text, int min, int max, string label, out string clean)
    {
        clean = (text ?? "").Trim();
        if (clean.Length < min) return min <= 1 ? $"{label} boş olamaz" : $"{label} en az {min} karakter olmalı";
        if (clean.Length > max) return $"{label} en fazla {max} karakter olabilir";
        return null;
    }
}
