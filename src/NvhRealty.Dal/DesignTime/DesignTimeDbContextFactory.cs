using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using NvhRealty.Dal.Context;

namespace NvhRealty.Dal.DesignTime;

/// <summary>
/// "dotnet ef migrations add" / "Add-Migration" komutları için. Uygulama çalışırken kullanılmaz.
/// Bağlantı dizesi NVH_CONNECTION ortam değişkeniyle değiştirilebilir.
/// </summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var cs = Environment.GetEnvironmentVariable("NVH_CONNECTION")
                 ?? "Server=(localdb)\\MSSQLLocalDB;Database=NvhRealty;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(cs).Options;
        return new AppDbContext(options);
    }
}
