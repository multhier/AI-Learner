using System.Reflection;
using WebKoy.Bll.Services.Interfaces;
using WebKoy.Core.Data;
using WebKoy.Dal.Context;
using WebKoy.Model.Entities;

namespace WebKoy.Tests;

/// <summary>Soğan mimarisinin bağımlılık kuralını derlenmiş assembly'ler üzerinden korur: bağımlılıklar yalnızca içe doğru.</summary>
public class ArchitectureTests
{
    private static readonly Assembly Core = typeof(IUnitOfWork).Assembly;
    private static readonly Assembly Model = typeof(Site).Assembly;
    private static readonly Assembly Bll = typeof(ISiteService).Assembly;
    private static readonly Assembly Dal = typeof(AppDbContext).Assembly;
    private static readonly Assembly Web = typeof(Program).Assembly;

    private static string[] Refs(Assembly a) => a.GetReferencedAssemblies().Select(r => r.Name!).ToArray();

    [Fact]
    public void Core_depends_on_no_project()
        => Assert.DoesNotContain(Refs(Core), r => r.StartsWith("WebKoy."));

    [Fact]
    public void Model_depends_only_on_Core()
        => Assert.Equal(["WebKoy.Core"], Refs(Model).Where(r => r.StartsWith("WebKoy.")).ToArray());

    [Fact]
    public void Bll_depends_on_Core_and_Model_and_not_on_EF_or_infrastructure()
    {
        var refs = Refs(Bll);
        Assert.Equal(["WebKoy.Core", "WebKoy.Model"], refs.Where(r => r.StartsWith("WebKoy.")).OrderBy(r => r).ToArray());
        Assert.DoesNotContain(refs, r => r.StartsWith("Microsoft.EntityFrameworkCore"));
        Assert.DoesNotContain(refs, r => r.StartsWith("Microsoft.AspNetCore.Mvc"));
    }

    [Fact]
    public void Dal_does_not_depend_on_Web()
        => Assert.DoesNotContain("WebKoy.Web", Refs(Dal));

    [Fact]
    public void Web_controllers_and_hubs_do_not_use_DbContext_or_repositories()
    {
        var forbidden = new[] { typeof(AppDbContext), typeof(IUnitOfWork) };
        var offenders = Web.GetTypes()
            .Where(t => t.Name.EndsWith("Controller") || t.Name.EndsWith("Hub") || t.Name.EndsWith("Middleware"))
            .SelectMany(t => t.GetConstructors().SelectMany(c => c.GetParameters())
                .Concat(t.GetMethods().Where(m => m.Name == "InvokeAsync").SelectMany(m => m.GetParameters()))
                .Where(p => forbidden.Any(f => f.IsAssignableFrom(p.ParameterType))
                            || p.ParameterType.Namespace?.StartsWith("WebKoy.Bll.Repositories") == true)
                .Select(p => $"{t.Name}({p.ParameterType.Name})"))
            .ToList();
        Assert.Empty(offenders);
    }

    [Fact]
    public void Every_entity_lives_in_its_own_file_named_after_it()
    {
        var dir = Path.Combine(SolutionRoot(), "src", "WebKoy.Model", "Entities");
        foreach (var t in Model.GetTypes().Where(t => t.Namespace == "WebKoy.Model.Entities" && t.IsClass && !t.IsNested))
            Assert.True(File.Exists(Path.Combine(dir, t.Name + ".cs")), $"{t.Name}.cs bulunamadı");
        Assert.False(File.Exists(Path.Combine(dir, "Entities.cs")));
    }

    private static string SolutionRoot()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d is not null && !File.Exists(Path.Combine(d.FullName, "WebKoy.sln"))) d = d.Parent;
        return d!.FullName;
    }
}
