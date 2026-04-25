document.addEventListener('DOMContentLoaded', () => {
    const shell = document.querySelector('.dm-shell');
    if (!shell || typeof signalR === 'undefined') return;

    const currentUserId = shell.dataset.currentUserId;
    const messagesEl = document.getElementById('dmMessages');
    const form = document.getElementById('dmMessageForm');
    const input = document.getElementById('dmMessageInput');
    const typingEl = document.getElementById('dmTyping');
    const presenceEl = document.getElementById('dmPresence');
    const conversationList = document.getElementById('dmConversationList');
    const searchInput = document.getElementById('dmUserSearch');
    const searchResults = document.getElementById('dmSearchResults');
    const defaultAvatar = '/images/default-avatar.svg';
    let activeConversationId = Number(shell.dataset.activeConversationId || 0);
    let activeUserId = shell.dataset.activeUserId || '';
    let typingTimer;
    let searchTimer;
    let isLoadingOlder = false;

    const connection = new signalR.HubConnectionBuilder()
        .withUrl('/chatHub')
        .withAutomaticReconnect()
        .build();

    connection.on('ReceiveMessage', (message) => {
        const normalized = normalizeMessage(message);
        updateConversationPreview(normalized);

        if (normalized.conversationId !== activeConversationId || !messagesEl) {
            if (normalized.senderId !== currentUserId) incrementUnread(normalized.conversationId);
            return;
        }

        appendMessage(normalized);
        scrollToBottom();

        if (normalized.senderId !== currentUserId) {
            connection.invoke('MarkSeen', activeConversationId).catch(console.error);
        }
    });

    connection.on('MessagesSeen', (conversationId) => {
        if (Number(conversationId) !== activeConversationId) return;
        document.querySelectorAll('.dm-message.mine .dm-status').forEach(status => {
            status.textContent = 'Seen';
        });
    });

    connection.on('MessagesDelivered', (conversationId) => {
        if (Number(conversationId) !== activeConversationId) return;
        document.querySelectorAll('.dm-message.mine .dm-status').forEach(status => {
            if (status.textContent !== 'Seen') status.textContent = 'Delivered';
        });
    });

    connection.on('ConversationSeen', (conversationId) => {
        if (Number(conversationId) !== activeConversationId) return;
        const badge = document.querySelector(`.dm-conversation[data-conversation-id="${conversationId}"] .dm-unread`);
        if (badge) {
            badge.textContent = '0';
            badge.classList.remove('show');
        }
    });

    connection.on('UserTyping', (conversationId, userId, isTyping) => {
        if (!typingEl || Number(conversationId) !== activeConversationId || userId !== activeUserId) return;
        typingEl.hidden = !isTyping;
    });

    connection.on('UserOnline', (userId) => setPresence(userId, true));
    connection.on('UserOffline', (userId) => setPresence(userId, false));

    connection.onreconnected(() => {
        if (activeConversationId) connection.invoke('MarkSeen', activeConversationId).catch(console.error);
    });

    connection.start()
        .then(() => {
            if (messagesEl) scrollToBottom();
            if (activeConversationId) connection.invoke('MarkSeen', activeConversationId).catch(console.error);
        })
        .catch(console.error);

    form?.addEventListener('submit', async (event) => {
        event.preventDefault();
        const content = input.value.trim();
        if (!content || !activeConversationId) return;

        input.value = '';
        await notifyTyping(false);

        try {
            await connection.invoke('SendMessage', activeConversationId, content);
        } catch (error) {
            input.value = content;
            console.error(error);
        }
    });

    input?.addEventListener('input', () => {
        if (!activeConversationId) return;
        notifyTyping(true);
        clearTimeout(typingTimer);
        typingTimer = setTimeout(() => notifyTyping(false), 1200);
    });

    messagesEl?.addEventListener('scroll', async () => {
        if (messagesEl.scrollTop > 24 || isLoadingOlder) return;

        const firstMessageId = messagesEl.querySelector('.dm-message')?.dataset.messageId;
        if (!firstMessageId) return;

        isLoadingOlder = true;
        const previousHeight = messagesEl.scrollHeight;
        const response = await fetch(`/Chat/Messages/${activeConversationId}?beforeMessageId=${firstMessageId}`);
        if (response.ok) {
            const messages = await response.json();
            messages.map(normalizeMessage).forEach(prependMessage);
            messagesEl.scrollTop = messagesEl.scrollHeight - previousHeight;
        }
        isLoadingOlder = false;
    });

    searchInput?.addEventListener('input', () => {
        clearTimeout(searchTimer);
        const term = searchInput.value.trim();
        if (!term) {
            searchResults.innerHTML = '';
            return;
        }

        searchTimer = setTimeout(async () => {
            const response = await fetch(`/Chat/SearchUsers?term=${encodeURIComponent(term)}`);
            if (!response.ok) return;

            const users = await response.json();
            searchResults.innerHTML = users.map(user => `
                <a class="dm-search-result" href="/Chat/With?userId=${encodeURIComponent(user.id)}">
                    <img class="dm-avatar" src="${escapeAttribute(user.profilePictureUrl || defaultAvatar)}" alt="${escapeAttribute(user.userName || 'user')}">
                    <span>
                        <strong>${escapeHtml(user.userName || 'user')}</strong>
                        <small class="d-block text-secondary">${escapeHtml(user.fullName || '')}</small>
                    </span>
                </a>
            `).join('');
        }, 220);
    });

    function normalizeMessage(message) {
        return {
            id: Number(message.id ?? message.Id),
            conversationId: Number(message.conversationId ?? message.ConversationId),
            senderId: message.senderId ?? message.SenderId,
            receiverId: message.receiverId ?? message.ReceiverId,
            content: message.content ?? message.Content,
            createdAt: message.createdAt ?? message.CreatedAt,
            isDelivered: Boolean(message.isDelivered ?? message.IsDelivered),
            isSeen: Boolean(message.isSeen ?? message.IsSeen)
        };
    }

    function appendMessage(message) {
        if (document.querySelector(`.dm-message[data-message-id="${message.id}"]`)) return;
        messagesEl.insertAdjacentHTML('beforeend', renderMessage(message));
    }

    function prependMessage(message) {
        if (document.querySelector(`.dm-message[data-message-id="${message.id}"]`)) return;
        messagesEl.insertAdjacentHTML('afterbegin', renderMessage(message));
    }

    function renderMessage(message) {
        const mine = message.senderId === currentUserId;
        const status = message.isSeen ? 'Seen' : message.isDelivered ? 'Delivered' : 'Sent';
        return `
            <article class="dm-message ${mine ? 'mine' : 'theirs'}" data-message-id="${message.id}">
                <div class="dm-bubble">${escapeHtml(message.content)}</div>
                <div class="dm-meta">
                    <time>${formatTime(message.createdAt)}</time>
                    ${mine ? `<span class="dm-status">${status}</span>` : ''}
                </div>
            </article>`;
    }

    function updateConversationPreview(message) {
        const item = document.querySelector(`.dm-conversation[data-conversation-id="${message.conversationId}"]`);
        if (!item) return;

        const preview = item.querySelector('.dm-preview');
        const time = item.querySelector('time');
        if (preview) preview.textContent = message.content;
        if (time) time.textContent = formatTime(message.createdAt);
        conversationList?.prepend(item);
    }

    function incrementUnread(conversationId) {
        const badge = document.querySelector(`.dm-conversation[data-conversation-id="${conversationId}"] .dm-unread`);
        if (!badge) return;
        badge.textContent = String((Number(badge.textContent) || 0) + 1);
        badge.classList.add('show');
    }

    function setPresence(userId, isOnline) {
        document.querySelectorAll(`.dm-conversation[data-other-user-id="${userId}"] .dm-online-dot`).forEach(dot => {
            dot.classList.toggle('is-online', isOnline);
        });

        if (userId === activeUserId && presenceEl) {
            presenceEl.textContent = isOnline ? 'Active now' : 'Offline';
        }
    }

    function scrollToBottom() {
        messagesEl.scrollTop = messagesEl.scrollHeight;
    }

    function notifyTyping(isTyping) {
        if (!connection || connection.state !== signalR.HubConnectionState.Connected || !activeConversationId) {
            return Promise.resolve();
        }

        return connection.invoke('Typing', activeConversationId, isTyping).catch(console.error);
    }

    function formatTime(value) {
        return new Date(value).toLocaleTimeString([], { hour: 'numeric', minute: '2-digit' });
    }

    function escapeHtml(value) {
        const div = document.createElement('div');
        div.textContent = value ?? '';
        return div.innerHTML;
    }

    function escapeAttribute(value) {
        return escapeHtml(value).replace(/"/g, '&quot;');
    }
});
