// Sağ alttaki destek sohbeti paneli (giriş yapmış kullanıcılar).
(() => {
    const root = document.getElementById('wk-chat');
    if (!root || !window.signalR) return;
    const myId = root.dataset.userId;
    const toggle = document.getElementById('wk-chat-toggle');
    const panel = document.getElementById('wk-chat-panel');
    const list = document.getElementById('wk-chat-list');
    const form = document.getElementById('wk-chat-form');
    const input = document.getElementById('wk-chat-input');
    const status = document.getElementById('wk-chat-status');
    const badge = document.getElementById('wk-chat-badge');
    let unread = 0, loaded = false;

    const connection = WkChat.createConnection();
    const showError = msg => { status.textContent = msg; status.classList.add('text-danger'); };
    const showStatus = msg => { status.textContent = msg; status.classList.remove('text-danger'); };
    const setUnread = n => { unread = n; badge.textContent = n; badge.hidden = n === 0; };
    const isOpen = () => !panel.hidden;

    connection.on('MessageReceived', msg => {
        if (msg.senderId === myId && msg.fromStaff) return; // yönetici kendi panelinde, kendi konuşmasında değil
        WkChat.upsert(list, msg, myId, connection, showError);
        list.querySelector('.wk-chat-empty')?.remove();
        if (!isOpen() && msg.senderId !== myId) setUnread(unread + 1);
    });
    connection.on('MessageEdited', msg => {
        if (list.querySelector(`[data-id="${msg.id}"]`)) WkChat.upsert(list, msg, myId, connection, showError);
    });
    connection.onreconnecting(() => showStatus('Bağlantı yeniden kuruluyor...'));
    connection.onreconnected(() => showStatus('Bağlı'));

    async function load() {
        const thread = await connection.invoke('LoadMine');
        list.innerHTML = '';
        if (thread.messages.length === 0)
            list.innerHTML = '<p class="wk-chat-empty text-muted small m-2">Merhaba! Sorunuzu yazın, ekibimiz buradan yanıt verecek. Gönderdiğiniz mesajları sonradan düzenleyebilirsiniz.</p>';
        thread.messages.forEach(m => WkChat.upsert(list, m, myId, connection, showError));
        list.scrollTop = list.scrollHeight;
        loaded = true;
    }

    toggle.addEventListener('click', async () => {
        panel.hidden = !panel.hidden;
        toggle.setAttribute('aria-expanded', String(isOpen()));
        if (isOpen()) {
            setUnread(0);
            input.focus();
            if (!loaded) { try { await load(); } catch (e) { showError(WkChat.errorText(e)); } }
        }
    });
    document.getElementById('wk-chat-close').addEventListener('click', () => toggle.click());

    form.addEventListener('submit', async e => {
        e.preventDefault();
        const text = input.value.trim();
        if (!text) return;
        input.disabled = true;
        try {
            const msg = await connection.invoke('Send', text);
            WkChat.upsert(list, msg, myId, connection, showError);
            list.querySelector('.wk-chat-empty')?.remove();
            input.value = '';
            showStatus('Gönderildi');
        } catch (err) { showError(WkChat.errorText(err)); }
        finally { input.disabled = false; input.focus(); }
    });
    input.addEventListener('keydown', e => { if (e.key === 'Enter' && !e.shiftKey) { e.preventDefault(); form.requestSubmit(); } });

    connection.start().then(() => showStatus('Bağlı')).catch(() => showError('Sohbete bağlanılamadı.'));
})();
