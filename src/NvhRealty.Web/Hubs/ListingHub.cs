using Microsoft.AspNetCore.SignalR;

namespace NvhRealty.Web.Hubs;

/// <summary>
/// İlan detay sayfasını açık tutan ziyaretçilere, yönetici ilanı güncellediğinde
/// fiyat/durum değişikliğini anında gösterir. Sunucudan istemciye tek yönlü.
/// </summary>
public sealed class ListingHub : Hub
{
    public const string Path = "/hubs/listings";
    public static string Group(int listingId) => $"listing-{listingId}";

    public Task Watch(int listingId) => Groups.AddToGroupAsync(Context.ConnectionId, Group(listingId));
}
