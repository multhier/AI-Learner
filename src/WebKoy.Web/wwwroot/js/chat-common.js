// Sohbet mesajlarını çizen ve düzenlemeyi yöneten ortak yardımcılar (panel + yönetici ekranı).
// Mesaj metinleri her zaman textContent ile yazılır (XSS'e karşı).
window.WkChat = (() => {
    const fmt = d => new Date(d.endsWith('Z') ? d : d + 'Z').toLocaleString('tr-TR', { dateStyle: 'short', timeStyle: 'short' });

    function createConnection() {
        return new signalR.HubConnectionBuilder()
            .withUrl('/hubs/chat')
            .withAutomaticReconnect()
            .build();
    }

    function errorText(err) {
        const m = (err && err.message) || String(err);
        const i = m.indexOf('HubException: ');
        return i >= 0 ? m.substring(i + 14) : 'Bir hata oluştu, tekrar deneyin.';
    }

    /** Mesajı listeye ekler ya da (aynı id varsa) yerinde günceller. */
    function upsert(list, msg, myId, connection, onError) {
        let el = list.querySelector(`[data-id="${msg.id}"]`);
        const isNew = !el;
        if (isNew) {
            el = document.createElement('div');
            el.dataset.id = msg.id;
            list.appendChild(el);
        }
        const mine = msg.senderId === myId;
        el.className = 'wk-msg ' + (mine ? 'wk-msg-mine' : 'wk-msg-other') + (msg.fromStaff ? ' wk-msg-staff' : '');
        el.innerHTML = '';

        const meta = document.createElement('div');
        meta.className = 'wk-msg-meta';
        meta.textContent = (msg.fromStaff ? '🛟 ' : '') + msg.senderName + ' · ' + fmt(msg.createdAt) + (msg.editedAt ? ' · düzenlendi' : '');
        const body = document.createElement('div');
        body.className = 'wk-msg-body';
        body.textContent = msg.body;
        el.append(meta, body);

        if (mine) {
            const btn = document.createElement('button');
            btn.type = 'button';
            btn.className = 'btn btn-link btn-sm p-0 wk-msg-edit';
            btn.textContent = '✏️ Düzenle';
            btn.addEventListener('click', () => startEdit(el, msg, connection, onError));
            el.appendChild(btn);
        }
        if (isNew) list.scrollTop = list.scrollHeight;
    }

    function startEdit(el, msg, connection, onError) {
        el.querySelector('.wk-msg-body').hidden = true;
        el.querySelector('.wk-msg-edit').hidden = true;
        const form = document.createElement('form');
        form.className = 'mt-1';
        const ta = document.createElement('textarea');
        ta.className = 'form-control form-control-sm';
        ta.rows = 2;
        ta.maxLength = 2000;
        ta.value = msg.body;
        const save = Object.assign(document.createElement('button'), { type: 'submit', className: 'btn btn-wk btn-sm mt-1', textContent: 'Kaydet' });
        const cancel = Object.assign(document.createElement('button'), { type: 'button', className: 'btn btn-link btn-sm mt-1', textContent: 'Vazgeç' });
        form.append(ta, save, cancel);
        el.appendChild(form);
        ta.focus();
        cancel.addEventListener('click', () => {
            form.remove();
            el.querySelector('.wk-msg-body').hidden = false;
            el.querySelector('.wk-msg-edit').hidden = false;
        });
        form.addEventListener('submit', async e => {
            e.preventDefault();
            try {
                await connection.invoke('Edit', msg.id, ta.value); // sunucu MessageEdited olayıyla herkesi günceller
            } catch (err) { onError(errorText(err)); }
        });
        ta.addEventListener('keydown', e => { if (e.key === 'Enter' && !e.shiftKey) { e.preventDefault(); form.requestSubmit(); } });
    }

    return { createConnection, upsert, errorText };
})();
