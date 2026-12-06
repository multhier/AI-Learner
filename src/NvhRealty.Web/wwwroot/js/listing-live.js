// İlan detay sayfası: yönetici ilanı güncellediğinde fiyat ve durum sayfa yenilenmeden değişir.
(function () {
    const el = document.querySelector('[data-live-listing]');
    if (!el || !window.signalR) return;
    const id = Number(el.dataset.liveListing);

    const connection = new signalR.HubConnectionBuilder().withUrl('/hubs/listings').withAutomaticReconnect().build();

    function notice(text, kind) {
        const box = document.getElementById('listing-live-notice');
        if (!box) return;
        box.className = 'alert alert-' + kind + ' py-2 small';
        box.textContent = text;
        box.hidden = false;
    }

    connection.on('ListingChanged', c => {
        if (c.id !== id) return;
        document.querySelectorAll('[data-live="price"]').forEach(x => x.textContent = c.price);
        document.querySelectorAll('[data-live="title"]').forEach(x => x.textContent = c.title);
        notice('Bu ilan az önce güncellendi (' + c.status + ').', c.isActive ? 'info' : 'warning');
    });
    connection.on('ListingDeleted', deleted => {
        if (deleted === id) notice('Bu ilan yayından kaldırıldı.', 'danger');
    });

    const watch = () => connection.invoke('Watch', id);
    connection.onreconnected(watch);
    connection.start().then(watch).catch(() => { });
})();
