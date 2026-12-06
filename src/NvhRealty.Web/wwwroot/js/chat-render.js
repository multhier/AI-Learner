// Ziyaretçi paneli ve yönetici ekranının ortak kullandığı mesaj çizimi.
// Metinler her zaman textContent ile yazılır (XSS'e karşı); HTML olarak yorumlanmaz.
window.NvhChat = (function () {
    const SenderType = { Visitor: 1, Staff: 2 };

    function time(iso) {
        const d = new Date(iso);
        return d.toLocaleTimeString('tr-TR', { hour: '2-digit', minute: '2-digit' });
    }

    /**
     * @param {object} m ChatMessageDto
     * @param {boolean} own Mesaj bu kullanıcıya mı ait (düzenle/sil gösterilir)
     * @param {{edit:(id:number, body:string)=>Promise, remove:(id:number)=>Promise}} actions
     */
    function render(m, own, actions) {
        const li = document.createElement('li');
        li.className = 'chat-msg ' + (own ? 'chat-msg-own' : 'chat-msg-other') + (m.isDeleted ? ' chat-msg-deleted' : '');
        li.dataset.id = m.id;

        const meta = document.createElement('div');
        meta.className = 'chat-meta';
        meta.textContent = m.senderName + ' · ' + time(m.sentAt) + (m.isEdited && !m.isDeleted ? ' · düzenlendi' : '');

        const body = document.createElement('div');
        body.className = 'chat-body';
        body.textContent = m.isDeleted ? 'Bu mesaj silindi.' : m.body;

        li.append(meta, body);

        if (own && !m.isDeleted && actions) {
            const tools = document.createElement('div');
            tools.className = 'chat-tools';
            const edit = button('Düzenle', () => startEdit(li, m, actions));
            const del = button('Sil', async () => {
                if (confirm('Mesaj silinsin mi?')) await actions.remove(m.id);
            });
            tools.append(edit, del);
            li.append(tools);
        }
        return li;
    }

    function button(text, onClick) {
        const b = document.createElement('button');
        b.type = 'button';
        b.className = 'btn btn-link btn-sm p-0 me-2';
        b.textContent = text;
        b.addEventListener('click', onClick);
        return b;
    }

    function startEdit(li, m, actions) {
        const body = li.querySelector('.chat-body');
        const tools = li.querySelector('.chat-tools');
        const box = document.createElement('textarea');
        box.className = 'form-control form-control-sm';
        box.maxLength = 1000;
        box.rows = 2;
        box.value = m.body;
        const save = button('Kaydet', async () => {
            const text = box.value.trim();
            if (!text) return;
            try { await actions.edit(m.id, text); } catch (e) { alert(errorText(e)); }
        });
        const cancel = button('Vazgeç', () => { box.replaceWith(body); bar.replaceWith(tools); });
        const bar = document.createElement('div');
        bar.className = 'chat-tools';
        bar.append(save, cancel);
        body.replaceWith(box);
        tools.replaceWith(bar);
        box.focus();
        box.addEventListener('keydown', e => {
            if (e.key === 'Enter' && !e.shiftKey) { e.preventDefault(); save.click(); }
            if (e.key === 'Escape') cancel.click();
        });
    }

    /** Var olan mesajı yerinde günceller ya da sona ekler. */
    function upsert(list, m, own, actions) {
        const el = render(m, own, actions);
        const existing = list.querySelector('[data-id="' + m.id + '"]');
        if (existing) existing.replaceWith(el); else list.append(el);
        list.scrollTop = list.scrollHeight;
    }

    function errorText(e) {
        const msg = (e && e.message) || String(e);
        const i = msg.indexOf('HubException:');
        return i >= 0 ? msg.substring(i + 13).trim() : 'İşlem yapılamadı.';
    }

    return { SenderType, render, upsert, errorText };
})();
