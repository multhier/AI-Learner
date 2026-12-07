namespace WebKoy.Bll.Dtos;

/// <summary>Kullanıcı sitesi sunulurken gereken en küçük bilgi (önbelleğe alınır).</summary>
public sealed record SiteLookup(int Id, string Name, bool IsBanned);
