using WebKoy.Core.Entities;

namespace WebKoy.Model.Entities;

/// <summary>Sitelerin keşfedilmesini sağlayan konu etiketi (ör. "sanat").</summary>
public class Tag : IEntity<int>
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public ICollection<SiteTag> Sites { get; set; } = new List<SiteTag>();
}
