// Sağ alttaki canlı sohbet paneli (SignalR /hubs/sohbet).
// Genel oda + özel mesajlar; kendi mesajını düzenleyip silebilirsin.
(function () {
    const panel = document.getElementById('chat');
    if (!panel || !window.signalR) return;

    const list = panel.querySelector('.chat-list');
    const room = panel.querySelector('.chat-room');
    const form = panel.querySelector('.chat-form');
    const badge = panel.querySelector('.chat-badge');
    const online = panel.querySelector('.chat-online');
    const me = window.sozluk.authorId();
    const myNick = document.body.dataset.nick || '';
    const STORE_KEY = 'sozluk.chat.open';
    let unread = 0;
    let currentRoom = '';           // '' = genel oda, aksi halde özel konuşma nick'i

    const time = (iso) => new Date(iso).toLocaleTimeString('tr-TR', { hour: '2-digit', minute: '2-digit' });
    const isOpen = () => !panel.classList.contains('collapsed');

    function setOpen(open) {
        panel.classList.toggle('collapsed', !open);
        document.body.classList.toggle('chat-open', open);
        panel.querySelector('.chat-toggle').setAttribute('aria-expanded', String(open));
        try { localStorage.setItem(STORE_KEY, open ? '1' : '0'); } catch { }
        if (open) {
            unread = 0; badge.hidden = true;
            list.scrollTop = list.scrollHeight;
            panel.querySelector('.chat-input')?.focus();
        }
    }
    panel.querySelector('.chat-toggle').onclick = () => setOpen(true);
    panel.querySelector('.chat-close').onclick = () => setOpen(false);

    function bump() {
        if (isOpen()) return;
        unread++; badge.textContent = unread; badge.hidden = false;
    }

    // --- mesaj çizimi (metin her zaman textContent ile eklenir: XSS yok) ---
    function render(m, kind) {
        const id = `${kind}-${m.id}`;
        let li = document.getElementById(id);
        if (!li) {
            li = document.createElement('li');
            li.id = id;
            li.dataset.id = m.id;
            li.dataset.kind = kind;
            li.innerHTML = '<span class="who"></span><span class="text"></span><span class="meta"><time></time><span class="edited"></span></span>';
            list.appendChild(li);
        }
        const senderId = kind === 'pub' ? m.authorId : m.senderId;
        const senderNick = kind === 'pub' ? m.authorNick : m.senderNick;
        const mine = me && senderId === me;
        li.classList.toggle('mine', !!mine);
        li.classList.toggle('deleted', !!m.isDeleted);
        li.querySelector('.who').textContent = mine ? '' : senderNick;
        li.querySelector('.text').textContent = m.isDeleted ? 'mesaj silindi' : m.body;
        li.querySelector('time').textContent = time(m.createdAt);
        li.querySelector('.edited').textContent = m.updatedAt && !m.isDeleted ? ' · düzenlendi' : '';

        li.querySelectorAll('.meta button').forEach(b => b.remove());
        if (mine && !m.isDeleted) {
            const edit = document.createElement('button');
            edit.type = 'button'; edit.textContent = 'düzenle'; edit.className = 'chat-edit';
            li.querySelector('.meta').appendChild(edit);
            if (kind === 'pub') {
                const del = document.createElement('button');
                del.type = 'button'; del.textContent = 'sil'; del.className = 'chat-del';
                li.querySelector('.meta').appendChild(del);
            }
        }
        return li;
    }

    function system(text) {
        const li = document.createElement('li');
        li.className = 'system';
        li.textContent = text;
        list.appendChild(li);
    }

    const scrollDown = () => { list.scrollTop = list.scrollHeight; };

    async function loadRoom(nick) {
        currentRoom = nick;
        list.innerHTML = '';
        const dmInput = panel.querySelector('.chat-dm-to');
        if (dmInput) dmInput.value = nick;
        if (!nick) {
            const res = await fetch('/api/sohbet');
            (await res.json()).forEach(m => render(m, 'pub'));
            if (!list.children.length) system('henüz mesaj yok, ilk sen yaz.');
        } else {
            const res = await fetch('/api/mesaj/' + encodeURIComponent(nick), { headers: { 'X-Requested-With': 'XMLHttpRequest' } });
            if (!res.ok) { system('konuşma açılamadı'); return; }
            const thread = await res.json();
            thread.messages.forEach(m => render(m, 'dm'));
            if (!thread.messages.length) system(`${nick} ile özel konuşma. ilk mesajı yaz.`);
        }
        scrollDown();
    }

    function ensureRoomOption(nick) {
        if (!nick || [...room.options].some(o => o.value === nick)) return;
        const opt = document.createElement('option');
        opt.value = nick; opt.textContent = '✉ ' + nick;
        room.appendChild(opt);
    }

    room.onchange = () => loadRoom(room.value);

    // --- SignalR ---
    const conn = new signalR.HubConnectionBuilder().withUrl('/hubs/sohbet').withAutomaticReconnect().build();

    conn.on('chatMessage', (m) => {
        if (currentRoom === '') { list.querySelector('.system')?.remove(); render(m, 'pub'); scrollDown(); }
        if (m.authorId !== me) bump();
    });
    conn.on('chatMessageUpdated', (m) => { if (currentRoom === '') render(m, 'pub'); });

    conn.on('privateMessage', (m) => {
        const other = m.senderId === me ? m.receiverNick : m.senderNick;
        ensureRoomOption(other);
        if (currentRoom === other) { list.querySelector('.system')?.remove(); render(m, 'dm'); scrollDown(); }
        else if (m.senderId !== me) system(`✉ ${m.senderNick} sana özel mesaj attı`);
        if (m.senderId !== me) bump();
    });
    conn.on('privateMessageUpdated', (m) => {
        const other = m.senderId === me ? m.receiverNick : m.senderNick;
        if (currentRoom === other) render(m, 'dm');
    });

    conn.on('online', (nicks) => {
        online.textContent = nicks.length ? `${nicks.length} çevrimiçi` : '';
        online.title = nicks.join(', ');
    });

    conn.start()
        .then(() => conn.invoke('Online'))
        .then(nicks => { online.textContent = nicks.length ? `${nicks.length} çevrimiçi` : ''; online.title = nicks.join(', '); })
        .catch(() => system('canlı bağlantı kurulamadı'));

    // --- gönderme / düzenleme / silme ---
    form?.addEventListener('submit', async (ev) => {
        ev.preventDefault();
        const input = form.querySelector('.chat-input');
        const to = form.querySelector('.chat-dm-to').value.trim();
        const body = input.value.trim();
        if (!body) return;
        try {
            if (to && to !== myNick) {
                await conn.invoke('SendPrivate', to, body);
                ensureRoomOption(to);
                if (currentRoom !== to) { room.value = to; await loadRoom(to); }
            } else {
                if (currentRoom !== '') { room.value = ''; await loadRoom(''); }
                await conn.invoke('Send', body);
            }
            input.value = '';
        } catch (err) {
            system(cleanError(err));
        }
    });

    list.addEventListener('click', async (ev) => {
        const li = ev.target.closest('li');
        if (!li) return;
        try {
            if (ev.target.classList.contains('chat-edit')) {
                const current = li.querySelector('.text').textContent;
                const text = prompt('mesajı düzenle', current);
                if (text === null || !text.trim() || text === current) return;
                await conn.invoke(li.dataset.kind === 'pub' ? 'Edit' : 'EditPrivate', Number(li.dataset.id), text);
            } else if (ev.target.classList.contains('chat-del')) {
                if (confirm('mesaj silinsin mi?')) await conn.invoke('Delete', Number(li.dataset.id));
            }
        } catch (err) {
            system(cleanError(err));
        }
    });

    const cleanError = (err) => String(err?.message || err).replace(/^.*HubException:\s*/, '');

    // Kayıtlı konuşmaları seçiciye ekle, genel odayı yükle, panel durumunu hatırla.
    (async () => {
        if (me) {
            try {
                const res = await fetch('/api/mesaj', { headers: { 'X-Requested-With': 'XMLHttpRequest' } });
                if (res.ok) (await res.json()).forEach(c => ensureRoomOption(c.otherNick));
            } catch { }
        }
        await loadRoom('');
        let open = false;
        try { open = localStorage.getItem(STORE_KEY) === '1'; } catch { }
        setOpen(open);
    })();
})();
