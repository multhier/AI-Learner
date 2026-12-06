namespace NvhRealty.Bll.Models;

/// <summary>Bir ilan güncellendiğinde canlı olarak ziyaretçilere gönderilen özet.</summary>
public sealed record ListingChange(int Id, string Title, string Price, string Status, bool IsActive);
