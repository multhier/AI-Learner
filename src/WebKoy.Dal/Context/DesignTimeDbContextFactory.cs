using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WebKoy.Dal.Context;

/// <summary>"dotnet ef migrations add" komutu için. Uygulama çalışırken kullanılmaz.</summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var cs = Environment.GetEnvironmentVariable("WEBKOY_DESIGN_CONNECTION")
                 ?? "Server=(localdb)\\MSSQLLocalDB;Database=WebKoy;Trusted_Connection=True";
        return new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(cs).Options);
    }
}
