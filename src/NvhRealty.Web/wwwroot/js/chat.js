// Sağ alttaki canlı destek paneli (ziyaretçi tarafı).
(function () {
    const root = document.getElementById('chat-widget');
    if (!root || !window.signalR) return;

    const $ = sel => root.querySelector(sel);
    const toggle = $('.chat-toggle'), panel = $('.chat-panel'), status = $('.chat-status');
    const start = $('.chat-start'), list = $('.chat-messages'), form = $('.chat-form'), typing = $('.chat-typing');
    const badge = $('.chat-badge'), input = form.querySelector('textarea');
    let conversation = null, unread = 0, typingTimer = null, lastTypingSent = 0;

    const connection = new signalR.HubConnectionBuilder()
        .withUrl(root.dataset.hub)
        .withAutomaticReconnect()
        .build();

    // Ziyaretçi yalnızca kendi (SenderType = Visitor) mesajlarını düzenleyip silebilir.
    // Asıl yetki kontrolü sunucuda (ChatService) yapılır; burası yalnızca düğmeleri gösterir.
    const isOwn = m => m.senderType === NvhChat.SenderType.Visitor;
    const actions = {
        edit: (id, body) => connection.invoke('Edit', id, body),
        remove: id => connection.invoke('Delete', id).catch(e => alert(NvhChat.errorText(e)))
    };

    function show(conv) {
        conversation = conv;
        start.hidden = true;
        list.hidden = false;
        form.hidden = false;
        list.replaceChildren(...conv.messages.map(m => NvhChat.render(m, isOwn(m), actions)));
        list.scrollTop = list.scrollHeight;
    }

    function setUnread(n) {
        unread = n;
        badge.textContent = n;
        badge.classList.toggle('d-none', n === 0);
    }

    function open(isOpen) {
        panel.hidden = !isOpen;
        toggle.setAttribute('aria-expanded', String(isOpen));
        if (isOpen) { setUnread(0); (form.hidden ? $('#chat-name') : input).focus(); }
    }

    toggle.addEventListener('click', () => open(panel.hidden));
    $('.chat-close').addEventListener('click', () => open(false));

    $('.chat-start-btn').addEventListener('click', async () => {
        try { show(await connection.invoke('Start', $('#chat-name').value)); input.focus(); }
        catch (e) { alert(NvhChat.errorText(e)); }
    });

    form.addEventListener('submit', async e => {
        e.preventDefault();
        const text = input.value.trim();
        if (!text || !conversation) return;
        input.value = '';
        try { await connection.invoke('Send', conversation.id, text); }
        catch (err) { input.value = text; alert(NvhChat.errorText(err)); }
    });

    input.addEventListener('keydown', e => {
        if (e.key === 'Enter' && !e.shiftKey) { e.preventDefault(); form.requestSubmit(); }
    });
    input.addEventListener('input', () => {
        if (conversation && Date.now() - lastTypingSent > 2000) {
            lastTypingSent = Date.now();
            connection.invoke('Typing', conversation.id).catch(() => { });
        }
    });

    connection.on('MessageReceived', m => {
        if (!conversation || m.conversationId !== conversation.id) return;
        NvhChat.upsert(list, m, isOwn(m), actions);
        typing.hidden = true;
        if (panel.hidden && !isOwn(m)) setUnread(unread + 1);
    });
    connection.on('MessageUpdated', m => {
        if (conversation && m.conversationId === conversation.id) NvhChat.upsert(list, m, isOwn(m), actions);
    });
    connection.on('Typing', id => {
        if (!conversation || id !== conversation.id) return;
        typing.hidden = false;
        clearTimeout(typingTimer);
        typingTimer = setTimeout(() => typing.hidden = true, 3000);
    });
    connection.on('ConversationClosed', id => {
        if (!conversation || id !== conversation.id) return;
        conversation = null;
        form.hidden = true;
        const li = document.createElement('li');
        li.className = 'chat-system';
        li.textContent = 'Sohbet danışman tarafından sonlandırıldı. Yeni bir sohbet başlatabilirsiniz.';
        list.append(li);
        start.hidden = false;
    });

    connection.onreconnecting(() => status.textContent = 'Yeniden bağlanıyor…');
    connection.onreconnected(async () => { status.textContent = 'Çevrimiçi'; const c = await connection.invoke('Resume'); if (c) show(c); });
    connection.onclose(() => status.textContent = 'Bağlantı kesildi');

    connection.start()
        .then(async () => {
            status.textContent = 'Çevrimiçi';
            const c = await connection.invoke('Resume');
            if (c) show(c);
        })
        .catch(() => status.textContent = 'Bağlanılamadı');
})();
