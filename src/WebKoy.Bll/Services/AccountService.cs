using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WebKoy.Bll.Abstractions;
using WebKoy.Bll.Common;
using WebKoy.Bll.Dtos;
using WebKoy.Bll.Options;
using WebKoy.Bll.Repositories;
using WebKoy.Bll.Services.Interfaces;
using WebKoy.Core.Exceptions;
using WebKoy.Model.Entities;
using WebKoy.Model.Rules;

namespace WebKoy.Bll.Services;

/// <summary>
/// Kayıt ve hesap silme. <see cref="UserManager{TUser}"/> bir Identity soyutlamasıdır (EF'e bağlı değildir);
/// Dal katmanı onu aynı DbContext ile kaydeder, bu yüzden Unit of Work transaction'ı kullanıcı + site oluşturmayı birlikte kapsar.
/// </summary>
public class AccountService(
    UserManager<AppUser> users,
    IAppUnitOfWork uow,
    ISiteProvisioner provisioner,
    ITagService tags,
    IFileStorage storage,
    IOptions<PlatformOptions> options,
    ILogger<AccountService> logger) : IAccountService
{
    private sealed class IdentityFailure(IdentityResult result) : Exception
    {
        public IdentityResult Result { get; } = result;
    }

    public async Task<string?> ValidateSiteNameAsync(string siteName)
    {
        var name = SiteNameRules.Normalize(siteName);
        if (SiteNameRules.Validate(name) is { } error) return error;
        if (await uow.Sites.NameExistsAsync(name) || await users.FindByNameAsync(name) is not null)
            return "Bu site adı alınmış.";
        return null;
    }

    public async Task<RegisterResult> RegisterAsync(RegisterRequest request)
    {
        var name = SiteNameRules.Normalize(request.SiteName);
        if (await ValidateSiteNameAsync(name) is { } nameError) return RegisterResult.Fail(nameError);

        var user = new AppUser { UserName = name, Email = request.Email.Trim() };
        Site? site = null;
        try
        {
            await uow.ExecuteInTransactionAsync(async ct =>
            {
                var created = await users.CreateAsync(user, request.Password);
                if (!created.Succeeded) throw new IdentityFailure(created);

                site = new Site { OwnerId = user.Id, Name = name };
                await uow.Sites.AddAsync(site, ct);
                await uow.SaveChangesAsync(ct);
                await provisioner.ProvisionAsync(site);
                site.UpdatedAt = site.CreatedAt; // başlangıç dosyaları "güncelleme" sayılmaz
                await tags.ReplaceTagsAsync(site, request.Tags);
                await uow.SaveChangesAsync(ct);
            });
        }
        catch (IdentityFailure f)
        {
            return new RegisterResult(false, f.Result.Errors.Select(IdentityErrorTranslator.Translate).ToList(), null, null);
        }

        if (options.Value.AdminEmails.Contains(user.Email, StringComparer.OrdinalIgnoreCase))
            await users.AddToRoleAsync(user, Roles.Admin);

        logger.LogInformation("Yeni site açıldı: {Site}", name);
        return new RegisterResult(true, [], user, site);
    }

    public async Task DeleteAccountAsync(string userId, string? confirmName)
    {
        var user = await users.FindByIdAsync(userId) ?? throw new NotFoundException("Kullanıcı bulunamadı.");
        var site = await uow.Sites.GetByOwnerAsync(userId) ?? throw new NotFoundException("Site bulunamadı.");
        if (!string.Equals(confirmName?.Trim(), site.Name, StringComparison.OrdinalIgnoreCase))
            throw new BusinessException("Silmek için site adınızı doğru yazmalısınız.");

        var siteId = site.Id;
        await uow.ExecuteInTransactionAsync(async ct =>
        {
            // Kullanıcıya bağlı "NoAction" ilişkiler (SQL Server çoklu cascade yolu kısıtı) elle temizlenir.
            uow.Follows.RemoveRange(await uow.Follows.GetByUserAsync(userId));
            uow.Likes.RemoveRange(await uow.Likes.GetByUserAsync(userId));
            uow.Comments.RemoveRange(await uow.Comments.GetByAuthorAsync(userId));
            foreach (var r in await uow.Reports.GetByReporterAsync(userId)) r.ReporterId = null;
            uow.ChatMessages.RemoveRange(await uow.ChatMessages.GetBySenderAsync(userId));
            if (await uow.ChatConversations.GetByUserAsync(userId) is { } conv) uow.ChatConversations.Remove(conv);
            await uow.SaveChangesAsync(ct);

            var deleted = await users.DeleteAsync(user); // Site ve dosya kayıtları cascade ile silinir.
            if (!deleted.Succeeded) throw new BusinessException("Hesap silinemedi.");
        });
        storage.DeleteSite(siteId);
        logger.LogInformation("Site silindi: {Site}", site.Name);
    }
}
