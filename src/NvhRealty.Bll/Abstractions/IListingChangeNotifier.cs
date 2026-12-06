using NvhRealty.Bll.Models;

namespace NvhRealty.Bll.Abstractions;

/// <summary>
/// İlan değiştiğinde dış dünyaya haber verir. Bll yalnızca bu arayüzü bilir;
/// Web katmanı bunu SignalR ile uygular (Dependency Inversion + Open/Closed:
/// e-posta, push bildirim gibi yeni bildirim yolları servis kodu değişmeden eklenebilir).
/// </summary>
public interface IListingChangeNotifier
{
    Task ListingChangedAsync(ListingChange change, CancellationToken ct = default);
    Task ListingDeletedAsync(int listingId, CancellationToken ct = default);
}
