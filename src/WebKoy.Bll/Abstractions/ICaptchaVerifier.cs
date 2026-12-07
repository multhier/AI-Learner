namespace WebKoy.Bll.Abstractions;

/// <summary>Kayıt formundaki CAPTCHA doğrulaması. Devre dışıysa her zaman true döner.</summary>
public interface ICaptchaVerifier
{
    bool Enabled { get; }
    string? SiteKey { get; }
    Task<bool> VerifyAsync(string? token, string? remoteIp);
}
