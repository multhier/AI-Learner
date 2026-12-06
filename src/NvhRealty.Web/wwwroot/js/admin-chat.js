// Yönetim paneli "Canlı Destek" ekranı.
(function () {
    const root = document.getElementById('staff-chat');
    if (!root || !window.signalR) return;

    const myUserId = root.dataset.userId;
    const listEl = document.getElementById('conversation-list');
    const messages = document.getElementById('staff-messages');
    const form = document.getElementById('staff-form');
    const input = form.querySelector('textarea');
    const title = document.getElementById('conversation-title');
    const closeBtn = document.getElementById('close-conversation');
    const typing = document.getElementById('staff-typing');
    const status = document.getElementById('staff-status');
    let current = null, typingTimer = null, lastTypingSent = 0;

    const connection = new signalR.HubConnectionBuilder().withUrl('/hubs/chat').withAutomaticReconnect().build();

    // Yönetici yalnızca kendi gönderdiği danışman mesajlarını düzenleyebilir (sunucu da kontrol eder).
    const isOwn = m => m.senderType === NvhChat.SenderType.Staff && m.staffUserId === myUserId;
    const actions = {
        edit: (id, body) => connection.invoke('Edit', id, body),
        remove: id => connection.invoke('Delete', id).catch(e => alert(NvhChat.errorText(e)))
    };

    function renderList(items) {
        listEl.replaceChildren();
        if (!items.length) {
            const empty = document.createElement('div');
            empty.className = 'list-group-item text-muted small';
            empty.textContent = 'Henüz sohbet yok.';
            listEl.append(empty);
            return;
        }
        for (const c of items) {
            const a = document.createElement('button');
            a.type = 'button';
            a.className = 'list-group-item list-group-item-action' + (current && current.id === c.id ? ' active' : '');
            const head = document.createElement('div');
            head.className = 'd-flex justify-content-between';
            const name = document.createElement('strong');
            name.textContent = c.visitorName + (c.isClosed ? ' (kapalı)' : '');
            head.append(name);
            if (c.unreadByStaff > 0) {
                const b = document.createElement('span');
                b.className = 'badge bg-danger rounded-pill';
                b.textContent = c.unreadByStaff;
                head.append(b);
            }
            const last = document.createElement('div');
            last.className = 'small text-truncate';
            last.textContent = c.lastMessage || '—';
            a.append(head, last);
            a.addEventListener('click', () => open(c.id));
            listEl.append(a);
        }
    }

    async function open(id) {
        const conv = await connection.invoke('OpenConversation', id);
        current = conv;
        title.textContent = conv.visitorName + (conv.isClosed ? ' (kapalı)' : '');
        messages.replaceChildren(...conv.messages.map(m => NvhChat.render(m, isOwn(m), actions)));
        messages.scrollTop = messages.scrollHeight;
        form.hidden = conv.isClosed;
        closeBtn.hidden = conv.isClosed;
        input.focus();
    }

    form.addEventListener('submit', async e => {
        e.preventDefault();
        const text = input.value.trim();
        if (!text || !current) return;
        input.value = '';
        try { await connection.invoke('Send', current.id, text); }
        catch (err) { input.value = text; alert(NvhChat.errorText(err)); }
    });
    input.addEventListener('keydown', e => {
        if (e.key === 'Enter' && !e.shiftKey) { e.preventDefault(); form.requestSubmit(); }
    });
    input.addEventListener('input', () => {
        if (current && Date.now() - lastTypingSent > 2000) {
            lastTypingSent = Date.now();
            connection.invoke('Typing', current.id).catch(() => { });
        }
    });
    closeBtn.addEventListener('click', async () => {
        if (current && confirm('Sohbet sonlandırılsın mı?')) {
            await connection.invoke('Close', current.id);
            form.hidden = true; closeBtn.hidden = true;
            title.textContent = current.visitorName + ' (kapalı)';
        }
    });

    connection.on('ConversationsChanged', renderList);
    connection.on('MessageReceived', m => {
        if (current && m.conversationId === current.id) {
            NvhChat.upsert(messages, m, isOwn(m), actions);
            typing.hidden = true;
            if (m.senderType === NvhChat.SenderType.Visitor) connection.invoke('OpenConversation', current.id).catch(() => { });
        }
    });
    connection.on('MessageUpdated', m => {
        if (current && m.conversationId === current.id) NvhChat.upsert(messages, m, isOwn(m), actions);
    });
    connection.on('Typing', id => {
        if (!current || id !== current.id) return;
        typing.hidden = false;
        clearTimeout(typingTimer);
        typingTimer = setTimeout(() => typing.hidden = true, 3000);
    });

    async function join() {
        renderList(await connection.invoke('JoinStaff'));
        status.textContent = 'Çevrimiçi';
        status.className = 'badge bg-success';
    }
    connection.onreconnecting(() => { status.textContent = 'Yeniden bağlanıyor…'; status.className = 'badge bg-warning'; });
    connection.onreconnected(join);
    connection.start().then(join).catch(() => { status.textContent = 'Bağlanılamadı'; status.className = 'badge bg-danger'; });
})();
