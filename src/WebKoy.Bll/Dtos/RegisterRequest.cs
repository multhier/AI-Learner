namespace WebKoy.Bll.Dtos;

public sealed record RegisterRequest(string SiteName, string Email, string Password, string? Tags);

public sealed record RegisterResult(bool Succeeded, IReadOnlyList<string> Errors, Model.Entities.AppUser? User, Model.Entities.Site? Site)
{
    public static RegisterResult Fail(params string[] errors) => new(false, errors, null, null);
}
