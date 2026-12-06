using NvhRealty.Bll.Abstractions;
using NvhRealty.Bll.DependencyInjection;
using NvhRealty.Core.Abstractions;
using NvhRealty.Dal.DependencyInjection;
using NvhRealty.Web.Hubs;
using NvhRealty.Web.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// --- Katmanlar (Onion): Bll = iş kuralları, Dal = EF Core + SQL Server + Identity ---
builder.Services.AddBll();
builder.Services.AddDal(builder.Configuration);

// --- Web katmanının Bll/Core soyutlamalarına verdiği uygulamalar ---
builder.Services.AddScoped<IFileStorage, LocalFileStorage>();
builder.Services.AddScoped<IListingChangeNotifier, SignalRListingChangeNotifier>();

builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/account/login";
    o.AccessDeniedPath = "/account/login";
});

builder.Services.AddControllersWithViews();
builder.Services.AddRouting(o => o.LowercaseUrls = true);
builder.Services.AddSignalR();

var app = builder.Build();

// --- Veritabanı: yoksa oluştur + migration + demo veriler (Visual Studio'da F5 yeterli) ---
if (app.Configuration.GetValue("Database:MigrateAndSeedOnStartup", true))
    await app.Services.InitializeDatabaseAsync(app.Configuration);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Home/StatusCode", "?code={0}");
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseMiddleware<ChatVisitorCookieMiddleware>();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapHub<ChatHub>(ChatHub.Path);
app.MapHub<ListingHub>(ListingHub.Path);
app.MapControllerRoute("areas", "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

app.Run();

public partial class Program { }
