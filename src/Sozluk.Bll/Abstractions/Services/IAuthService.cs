using Sozluk.Bll.Dtos;
using Sozluk.Core.Results;

namespace Sozluk.Bll.Abstractions.Services;

/// <summary>Kayıt/giriş/çıkış. Gerçekleştirimi ASP.NET Core Identity ile Dal katmanındadır.</summary>
public interface IAuthService
{
    Task<Result> RegisterAsync(RegisterRequest request, CancellationToken ct = default);

    Task<Result> LoginAsync(LoginRequest request, CancellationToken ct = default);

    Task LogoutAsync();
}
