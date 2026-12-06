using NvhRealty.Model.Entities;

namespace NvhRealty.Bll.Models;

public sealed record AgentDirectoryQuery(string? Letter, string? Language, string? Name);

public sealed class AgentDirectory
{
    public IReadOnlyList<Agent> Management { get; init; } = Array.Empty<Agent>();
    public IReadOnlyList<Agent> Agents { get; init; } = Array.Empty<Agent>();
    public IReadOnlyList<string> Languages { get; init; } = Array.Empty<string>();
}

public sealed class AgentProfile
{
    public required Agent Agent { get; init; }
    public IReadOnlyList<Listing> Listings { get; init; } = Array.Empty<Listing>();
    public IReadOnlyList<Testimonial> Testimonials { get; init; } = Array.Empty<Testimonial>();
}
