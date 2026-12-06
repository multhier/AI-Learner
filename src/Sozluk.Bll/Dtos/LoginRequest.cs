namespace Sozluk.Bll.Dtos;

public sealed record LoginRequest(string NickOrEmail, string Password, bool RememberMe = true);
