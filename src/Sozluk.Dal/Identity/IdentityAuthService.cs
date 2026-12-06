using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Sozluk.Bll.Abstractions;
using Sozluk.Bll.Abstractions.Services;
using Sozluk.Bll.Dtos;
using Sozluk.Core.Results;
using Sozluk.Model.Entities;
using Sozluk.Model.Enums;

namespace Sozluk.Dal.Identity;

/// <summary>Bll'deki IAuthService portunun ASP.NET Core Identity ile gerçekleştirimi.</summary>
public sealed class IdentityAuthService(
    UserManager<AppUser> users,
    SignInManager<AppUser> signIn,
    ISozlukUnitOfWork uow) : IAuthService
{
    private static readonly System.Globalization.CultureInfo Turkish = new("tr-TR");

    public async Task<Result> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var nick = (request.Nick ?? "").Trim().ToLower(Turkish);
        var email = (request.Email ?? "").Trim().ToLowerInvariant();
        if (nick.Length < 3 || nick.Length > 40) return Result.Invalid("nick 3-40 karakter olmalı");
        if (await uow.Authors.GetByNickAsync(nick, ct) != null) return Result.Fail(ResultError.Conflict, "bu nick alınmış");

        // Author (domain) ve AppUser (Identity) birlikte oluşmalı: tek transaction.
        await using var tx = await uow.BeginTransactionAsync(ct);

        var author = new Author { Nick = nick, Role = AuthorRole.Caylak };
        await uow.Authors.AddAsync(author, ct);
        await uow.SaveChangesAsync(ct);

        var user = new AppUser { UserName = nick, Email = email, AuthorId = author.Id };
        var created = await users.CreateAsync(user, request.Password);
        if (!created.Succeeded)
        {
            await tx.RollbackAsync(ct);
            return Result.Invalid(string.Join(", ", created.Errors.Select(e => e.Description)));
        }

        await tx.CommitAsync(ct);
        await signIn.SignInAsync(user, isPersistent: true);
        return Result.Ok();
    }

    public async Task<Result> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var key = (request.NickOrEmail ?? "").Trim();
        var user = await users.FindByNameAsync(key.ToLower(Turkish)) ?? await users.FindByEmailAsync(key);
        if (user == null) return Result.Invalid("kullanıcı adı ya da şifre hatalı");

        var author = await uow.Authors.GetByIdAsync(user.AuthorId, ct);
        if (author is { IsBanned: true }) return Result.Forbidden("hesabın askıya alınmış");

        var result = await signIn.PasswordSignInAsync(user, request.Password, request.RememberMe, lockoutOnFailure: true);
        if (result.IsLockedOut) return Result.Forbidden("çok fazla hatalı deneme, biraz sonra tekrar dene");
        return result.Succeeded ? Result.Ok() : Result.Invalid("kullanıcı adı ya da şifre hatalı");
    }

    public Task LogoutAsync() => signIn.SignOutAsync();
}
