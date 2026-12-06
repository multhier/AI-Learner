using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.WebEncoders;
using Sozluk.Bll;
using Sozluk.Bll.Abstractions.Infrastructure;
using Sozluk.Dal;
using Sozluk.Web.Formatting;
using Sozluk.Web.Hubs;
using Sozluk.Web.Realtime;

var builder = WebApplication.CreateBuilder(args);

// --- Katmanlar (Composition Root) ---
builder.Services.AddBll();                          // uygulama servisleri
builder.Services.AddDal(builder.Configuration);     // EF Core + Unit of Work + Identity

// --- Sunum katmanının kendi servisleri ---
builder.Services.AddSingleton<IEntryFormatter, EntryFormatter>();
builder.Services.AddSingleton<IPresenceTracker, PresenceTracker>();
builder.Services.AddSingleton<IUserIdProvider, AuthorIdUserIdProvider>();
builder.Services.AddScoped<IRealtimeNotifier, SignalRRealtimeNotifier>();
builder.Services.AddSignalR();

builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/giris";
    o.LogoutPath = "/cikis";
    o.AccessDeniedPath = "/giris";
    o.ExpireTimeSpan = TimeSpan.FromDays(30);
    o.SlidingExpiration = true;
    // AJAX ve SignalR isteklerinde giriş sayfasına yönlendirmek yerine 401 dön.
    o.Events.OnRedirectToLogin = ctx =>
    {
        if (ctx.Request.Headers.XRequestedWith == "XMLHttpRequest" || ctx.Request.Path.StartsWithSegments("/api"))
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
        else
            ctx.Response.Redirect(ctx.RedirectUri);
        return Task.CompletedTask;
    };
});

// Türkçe karakterler HTML entity'ye çevrilmesin.
builder.Services.Configure<WebEncoderOptions>(o => o.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

builder.Services.AddControllersWithViews(o => o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/hata");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<SozlukHub>("/hubs/sozluk");
app.MapHub<ChatHub>("/hubs/sohbet");

// Visual Studio'da F5: veritabanı yoksa oluşturulur, migration'lar uygulanır, örnek veri eklenir.
await using (var scope = app.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<IDatabaseInitializer>().InitializeAsync();
}

app.Run();

/// <summary>Entegrasyon testleri için görünür.</summary>
public partial class Program;
