// Ortak yardımcılar: AJAX POST (antiforgery ile), oy/favori/şikayet, editör butonları, mesaj düzenleme.
window.sozluk = (function () {
    const token = () => document.querySelector('#af input[name="__RequestVerificationToken"]')?.value;

    async function post(url, data) {
        const res = await fetch(url, {
            method: 'POST',
            headers: {
                'RequestVerificationToken': token(),
                'X-Requested-With': 'XMLHttpRequest',
                'Content-Type': 'application/x-www-form-urlencoded'
            },
            body: new URLSearchParams(data || {})
        });
        if (res.status === 401) { location.href = '/giris?returnUrl=' + encodeURIComponent(location.pathname); return null; }
        const json = await res.json().catch(() => null);
        if (!res.ok) { alert(json?.error || 'işlem başarısız'); return null; }
        return json;
    }

    const authorId = () => Number(document.body.dataset.authorId || 0) || null;

    function wrapSelection(textarea, kind) {
        const map = { bkz: ['(bkz: ', ')'], hede: ['`', '`'], ara: ['(ara: ', ')'] };
        const [a, b] = map[kind];
        const s = textarea.selectionStart, e = textarea.selectionEnd, sel = textarea.value.slice(s, e);
        textarea.setRangeText(a + sel + b, s, e, 'end');
        if (!sel) textarea.setSelectionRange(s + a.length, s + a.length);
        textarea.focus();
    }

    document.addEventListener('click', async (ev) => {
        const btn = ev.target.closest('button');
        if (!btn) return;
        const entry = btn.closest('.entry');

        if (entry && btn.classList.contains('vote')) {
            ev.preventDefault();
            const r = await post(`/entry/${entry.dataset.id}/oy`, { value: btn.dataset.value });
            if (!r) return;
            entry.querySelector('.vote.up span').textContent = r.up;
            entry.querySelector('.vote.down span').textContent = r.down;
            entry.querySelector('.vote.up').classList.toggle('on', r.mine > 0);
            entry.querySelector('.vote.down').classList.toggle('on', r.mine < 0);
        } else if (entry && btn.classList.contains('fav')) {
            ev.preventDefault();
            const r = await post(`/entry/${entry.dataset.id}/favori`);
            if (!r) return;
            btn.querySelector('span').textContent = r.count;
            btn.classList.toggle('on', r.mine);
        } else if (entry && btn.classList.contains('report')) {
            ev.preventDefault();
            const reason = prompt('şikayet sebebi?');
            if (reason === null) return;
            if (await post(`/entry/${entry.dataset.id}/sikayet`, { reason })) {
                btn.textContent = 'şikayet edildi';
                btn.disabled = true;
            }
        } else if (btn.dataset.wrap) {
            ev.preventDefault();
            wrapSelection(btn.closest('form, .inline-editor').querySelector('textarea'), btn.dataset.wrap);
        } else if (btn.classList.contains('msg-edit')) {
            const msg = btn.closest('.msg');
            const body = msg.querySelector('.msg-body');
            const text = prompt('mesajı düzenle', body.textContent);
            if (text === null || !text.trim()) return;
            const r = await post(`/mesaj/duzenle/${msg.dataset.id}`, { body: text });
            if (r) body.textContent = r.body;
        }
    });

    return { post, authorId, wrapSelection };
})();
