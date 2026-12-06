// Başlık sayfası canlı güncelleme (SignalR /hubs/sozluk) + satır içi entry düzenleme.
(function () {
    const root = document.getElementById('topic');
    if (!root || !window.signalR) return;
    const topicId = Number(root.dataset.topicId);
    const list = root.querySelector('.entries') || root;
    const dot = root.querySelector('.live-dot');
    const fmtDate = (iso) => new Date(iso).toLocaleString('tr-TR', { day: '2-digit', month: '2-digit', year: 'numeric', hour: '2-digit', minute: '2-digit' });

    const conn = new signalR.HubConnectionBuilder().withUrl('/hubs/sozluk').withAutomaticReconnect().build();

    conn.on('entryAdded', async (e) => {
        if (document.getElementById('e' + e.id)) return;
        if (root.dataset.liveAppend !== 'true') {
            root.querySelector('.live-notice')?.removeAttribute('hidden');
            return;
        }
        const res = await fetch(`/entry/${e.id}/kart`);
        if (!res.ok) return;
        const tmp = document.createElement('div');
        tmp.innerHTML = (await res.text()).trim();
        const card = tmp.firstElementChild;
        root.querySelector('.empty')?.remove();
        list.appendChild(card);
        card.classList.add('flash');
    });

    conn.on('entryUpdated', (e) => {
        const card = document.getElementById('e' + e.id);
        if (!card) return;
        applyUpdate(card, e);
        card.classList.remove('flash'); void card.offsetWidth; card.classList.add('flash');
    });

    conn.on('entryDeleted', (e) => document.getElementById('e' + e.id)?.remove());

    conn.on('voteChanged', (e) => {
        const card = document.getElementById('e' + e.id);
        if (!card) return;
        card.querySelector('.vote.up span').textContent = e.up;
        card.querySelector('.vote.down span').textContent = e.down;
    });

    const setLive = (on) => dot?.classList.toggle('on', on);
    conn.onreconnected(() => { setLive(true); conn.invoke('JoinTopic', topicId); });
    conn.onreconnecting(() => setLive(false));
    conn.start().then(() => { setLive(true); return conn.invoke('JoinTopic', topicId); }).catch(() => setLive(false));

    function applyUpdate(card, e) {
        const content = card.querySelector('.entry-content');
        content.innerHTML = e.html;          // sunucuda encode edilip biçimlendirilmiş güvenli HTML
        content.dataset.raw = e.raw;
        if (e.updatedAt) card.querySelector('.edited').textContent = ' ~ ' + fmtDate(e.updatedAt);
    }

    // --- satır içi düzenleme ---
    document.addEventListener('click', async (ev) => {
        const link = ev.target.closest('a.edit-link');
        if (!link) return;
        const card = link.closest('.entry');
        if (!card || card.querySelector('.inline-editor')) { ev.preventDefault(); return; }
        ev.preventDefault();

        const content = card.querySelector('.entry-content');
        const editor = document.createElement('div');
        editor.className = 'inline-editor';
        editor.innerHTML = `
            <div class="editor-buttons">
                <button type="button" data-wrap="bkz">(bkz: )</button>
                <button type="button" data-wrap="hede">\`hede\`</button>
                <button type="button" data-wrap="ara">(ara: )</button>
            </div>
            <textarea rows="6" maxlength="10000" aria-label="entry düzenle"></textarea>
            <div class="row">
                <button type="button" class="primary save">kaydet</button>
                <button type="button" class="linklike cancel">vazgeç</button>
            </div>`;
        const ta = editor.querySelector('textarea');
        ta.value = content.dataset.raw;
        content.classList.add('editing');
        content.after(editor);
        ta.focus();

        const close = () => { editor.remove(); content.classList.remove('editing'); };
        editor.querySelector('.cancel').onclick = close;
        ta.addEventListener('keydown', (k) => {
            if (k.key === 'Escape') close();
            if (k.key === 'Enter' && (k.ctrlKey || k.metaKey)) editor.querySelector('.save').click();
        });
        editor.querySelector('.save').onclick = async () => {
            const r = await window.sozluk.post(`/entry/${card.dataset.id}/duzenle`, { content: ta.value });
            if (!r) return;
            applyUpdate(card, r);
            close();
        };
    });
})();
