document.addEventListener('DOMContentLoaded', function () {
    const app = window.InstagramCloneApp;
    if (!app || typeof signalR === 'undefined') return;

    const connection = new signalR.HubConnectionBuilder()
        .withUrl('/notificationHub')
        .withAutomaticReconnect()
        .build();

    connection.on('UpdateLikeCount', (postId, count) => {
        const post = document.querySelector(`.ig-post .ig-like-btn[data-post-id="${postId}"]`)?.closest('.ig-post');
        if (!post) return;

        const countEl = post.querySelector('.like-count');
        if (countEl) {
            countEl.textContent = count;
            countEl.classList.add('animate-in');
            setTimeout(() => countEl.classList.remove('animate-in'), 300);
        }
    });

    connection.on('ReceiveNewComment', (postId, html, count) => {
        const list = document.getElementById(`comments-list-${postId}`);
        if (list) {
            const tempDiv = document.createElement('div');
            tempDiv.innerHTML = html.trim();
            const newCommentEl = tempDiv.firstElementChild;
            const commentId = newCommentEl?.id;

            if (commentId && !document.getElementById(commentId)) {
                list.insertAdjacentElement('afterbegin', newCommentEl);
                newCommentEl.classList.add('animate-in');
            }
        }

        const countBadge = document.querySelector(`.js-comment-count-${postId}`);
        if (countBadge) countBadge.textContent = count;
    });

    connection.on('CommentDeleted', (postId, commentId, count) => {
        const commentEl = document.getElementById(`comment-${commentId}`);
        if (commentEl) {
            commentEl.classList.add('animate-out');
            setTimeout(() => commentEl.remove(), 300);
        }

        const countBadge = document.querySelector(`.js-comment-count-${postId}`);
        if (countBadge) countBadge.textContent = count;
    });

    connection.on('CommentEdited', (commentId, content) => {
        const commentEl = document.getElementById(`comment-${commentId}`);
        if (!commentEl) return;

        const textEl = commentEl.querySelector('.js-comment-text');
        if (textEl) {
            textEl.textContent = content;
            textEl.closest('.ig-comment-item')?.classList.add('bg-light');
            setTimeout(() => textEl.closest('.ig-comment-item')?.classList.remove('bg-light'), 1000);
        }
    });

    connection.on('NotifyNewNotification', (message) => {
        const badge = document.querySelector('.notification-badge');
        if (badge) {
            const current = parseInt(badge.textContent) || 0;
            badge.textContent = current + 1;
            badge.style.display = 'flex';
            badge.animate(
                [{ transform: 'scale(1)' }, { transform: 'scale(1.3)' }, { transform: 'scale(1)' }],
                { duration: 300 }
            );
        }

        app.showToast(message);
    });

    connection.start().catch(err => console.error(err.toString()));
});
