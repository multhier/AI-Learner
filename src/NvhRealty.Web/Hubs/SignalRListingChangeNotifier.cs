using Microsoft.AspNetCore.SignalR;
using NvhRealty.Bll.Abstractions;
using NvhRealty.Bll.Models;

namespace NvhRealty.Web.Hubs;

/// <summary>Bll'deki <see cref="IListingChangeNotifier"/> soyutlamasının SignalR uygulaması.</summary>
public sealed class SignalRListingChangeNotifier : IListingChangeNotifier
{
    private readonly IHubContext<ListingHub> _hub;
    public SignalRListingChangeNotifier(IHubContext<ListingHub> hub) => _hub = hub;

    public Task ListingChangedAsync(ListingChange change, CancellationToken ct = default) =>
        _hub.Clients.Group(ListingHub.Group(change.Id)).SendAsync("ListingChanged", change, ct);

    public Task ListingDeletedAsync(int listingId, CancellationToken ct = default) =>
        _hub.Clients.Group(ListingHub.Group(listingId)).SendAsync("ListingDeleted", listingId, ct);
}
