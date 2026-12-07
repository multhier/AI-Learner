namespace WebKoy.Bll.Dtos;

public sealed record SiteSettingsDto(string Name, string? Title, string? Description, string Tags, DateTime? ApiKeyCreatedAt);
