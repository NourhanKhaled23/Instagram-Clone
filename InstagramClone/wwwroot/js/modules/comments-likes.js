document.addEventListener('DOMContentLoaded', function () {
    const app = window.InstagramCloneApp;
    if (!app) return;

    const likingPosts = new Set();

    async function toggleLike(postId, likeBtn) {
        if (!likeBtn || likingPosts.has(postId)) return;
        likingPosts.add(postId);

        const heartIcon = likeBtn.querySelector('.heart-icon');
        const postElement = likeBtn.closest('.ig-post');
        const likeCountElement = postElement?.querySelector('.like-count');

        try {
            const response = await fetch('/PostInteractions/ToggleLike', {
                method: 'POST',
                headers: {
                    'X-Requested-With': 'XMLHttpRequest',
                    'Content-Type': 'application/x-www-form-urlencoded',
                    'RequestVerificationToken': app.getCsrfToken()
                },
                body: `postId=${postId}`
            });

            if (response.ok) {
                const data = await response.json();
                if (data.liked) {
                    likeBtn.classList.add('liked');
                    if (heartIcon) heartIcon.classList.replace('bi-heart', 'bi-heart-fill');
                } else {
                    likeBtn.classList.remove('liked');
                    if (heartIcon) heartIcon.classList.replace('bi-heart-fill', 'bi-heart');
                }
                if (likeCountElement) likeCountElement.textContent = data.count;
            }
        } catch (error) {
            console.error('Like error:', error);
        } finally {
            likingPosts.delete(postId);
        }
    }

    async function submitComment(input) {
        const content = input.value.trim();
        const postId = input.getAttribute('data-post-id');
        if (!content) return;

        const btn = input.closest('.input-group')?.querySelector('.js-post-comment-btn');
        if (btn) btn.disabled = true;

        try {
            const response = await fetch('/PostInteractions/AddComment', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded',
                    'X-Requested-With': 'XMLHttpRequest',
                    'RequestVerificationToken': app.getCsrfToken()
                },
                body: `postId=${postId}&content=${encodeURIComponent(content)}`
            });

            if (response.ok) {
                const html = await response.text();
                const list = document.getElementById(`comments-list-${postId}`);
                if (list) {
                    list.querySelector('.ig-details-empty-comments')?.remove();

                    const tempDiv = document.createElement('div');
                    tempDiv.innerHTML = html.trim();
                    const newCommentEl = tempDiv.firstElementChild;
                    const commentId = newCommentEl?.id;

                    if (commentId && !document.getElementById(commentId)) {
                        list.insertAdjacentElement('afterbegin', newCommentEl);
                        newCommentEl.classList.add('animate-in');
                    }
                }

                const count = response.headers.get('X-Comment-Count');
                const countBadge = document.querySelector(`.js-comment-count-${postId}`);
                if (countBadge && count) countBadge.textContent = count;

                input.value = '';
            }
        } catch (error) {
            console.error('Add comment error:', error);
        } finally {
            if (btn) btn.disabled = input.value.trim().length === 0;
        }
    }

    async function deleteComment(btn) {
        const commentId = btn.getAttribute('data-comment-id');
        const postId = btn.getAttribute('data-post-id');
        if (!commentId) return;

        app.showConfirmModal({
            title: 'Delete comment?',
            text: 'Are you sure you want to delete this comment?',
            confirmText: 'Delete',
            onConfirm: async () => {
                try {
                    const response = await fetch('/PostInteractions/DeleteComment', {
                        method: 'POST',
                        headers: {
                            'Content-Type': 'application/x-www-form-urlencoded',
                            'X-Requested-With': 'XMLHttpRequest',
                            'RequestVerificationToken': app.getCsrfToken()
                        },
                        body: `commentId=${commentId}&postId=${postId}`
                    });

                    if (response.ok) {
                        const data = await response.json();
                        const commentEl = document.getElementById(`comment-${commentId}`);
                        if (commentEl) {
                            commentEl.classList.add('animate-out');
                            setTimeout(() => commentEl.remove(), 300);
                        }

                        const countBadge = document.querySelector(`.js-comment-count-${postId}`);
                        if (countBadge) countBadge.textContent = data.commentCount;
                    }
                } catch (error) {
                    console.error('Delete error:', error);
                }
            }
        });
    }

    document.addEventListener('dblclick', function (e) {
        const media = e.target.closest('.js-post-media');
        if (!media) return;

        const postElement = media.closest('.ig-post');
        const likeBtn = postElement?.querySelector('.ig-like-btn');
        const overlayHeart = postElement?.querySelector('.center-heart-overlay');

        if (overlayHeart) {
            overlayHeart.classList.remove('animate');
            void overlayHeart.offsetWidth;
            overlayHeart.classList.add('animate');
        }

        if (likeBtn && !likeBtn.classList.contains('liked')) {
            const postId = likeBtn.getAttribute('data-post-id');
            toggleLike(postId, likeBtn);
        }
    });

    document.addEventListener('input', function (e) {
        if (e.target.classList.contains('js-comment-input')) {
            const btn = e.target.closest('.input-group')?.querySelector('.js-post-comment-btn');
            if (btn) btn.disabled = e.target.value.trim().length === 0;
        }
    });

    document.addEventListener('keydown', function (e) {
        if (e.target.classList.contains('js-comment-input') && e.key === 'Enter') {
            submitComment(e.target);
        }
        if (e.target.classList.contains('js-edit-input') && e.key === 'Enter') {
            const saveBtn = e.target.closest('.js-comment-text')?.querySelector('.js-save-edit-btn');
            if (saveBtn) saveBtn.click();
        }
        if (e.target.classList.contains('js-edit-input') && e.key === 'Escape') {
            const cancelBtn = e.target.closest('.js-comment-text')?.querySelector('.js-cancel-edit-btn');
            if (cancelBtn) cancelBtn.click();
        }
    });

    document.addEventListener('click', async function (e) {
        const likeBtn = e.target.closest('.ig-like-btn');
        if (likeBtn) {
            const postId = likeBtn.getAttribute('data-post-id');
            toggleLike(postId, likeBtn);
            return;
        }

        const emoji = e.target.closest('.js-emoji');
        if (emoji) {
            const picker = emoji.closest('.ig-emoji-picker');
            const input = picker?.nextElementSibling?.querySelector('.js-comment-input');
            const btn = picker?.nextElementSibling?.querySelector('.js-post-comment-btn');
            if (input && btn) {
                input.value += emoji.getAttribute('data-emoji');
                input.focus();
                btn.disabled = false;
            }
            return;
        }

        const replyBtn = e.target.closest('.js-reply-comment-btn');
        if (replyBtn) {
            const username = replyBtn.getAttribute('data-username');
            const postId = replyBtn.getAttribute('data-post-id');
            const input = document.querySelector(`.js-comment-input[data-post-id="${postId}"]`);
            if (input) {
                input.value = `@${username} `;
                input.focus();
                const btn = input.closest('.input-group')?.querySelector('.js-post-comment-btn');
                if (btn) btn.disabled = false;
                input.scrollIntoView({ behavior: 'smooth', block: 'center' });
            }
            return;
        }

        const commentBtn = e.target.closest('.js-post-comment-btn');
        if (commentBtn) {
            const input = commentBtn.closest('.input-group')?.querySelector('.js-comment-input');
            if (input) submitComment(input);
            return;
        }

        const deleteBtn = e.target.closest('.js-delete-comment-btn');
        if (deleteBtn) {
            deleteComment(deleteBtn);
            return;
        }

        const editBtn = e.target.closest('.js-edit-comment-btn');
        if (editBtn) {
            const commentId = editBtn.getAttribute('data-comment-id');
            const commentItem = editBtn.closest('.ig-comment-item');
            const textSpan = commentItem?.querySelector('.js-comment-text');
            const originalText = textSpan?.textContent?.trim() || '';

            if (!textSpan || !commentItem) return;

            textSpan.innerHTML = `
                <div class="edit-mode-container py-1">
                    <input type="text" class="form-control form-control-sm js-edit-input" value="${originalText}">
                    <div class="mt-2 d-flex gap-2">
                        <button class="btn btn-sm btn-primary js-save-edit-btn" data-comment-id="${commentId}">Save</button>
                        <button class="btn btn-sm btn-link text-secondary p-0 js-cancel-edit-btn" data-original-text="${originalText}">Cancel</button>
                    </div>
                </div>
            `;

            const input = textSpan.querySelector('.js-edit-input');
            input?.focus();
            if (input) input.setSelectionRange(input.value.length, input.value.length);

            commentItem.querySelector('.ig-moderation-actions')?.classList.add('d-none');
            return;
        }

        const cancelBtn = e.target.closest('.js-cancel-edit-btn');
        if (cancelBtn) {
            const textSpan = cancelBtn.closest('.js-comment-text');
            const originalText = cancelBtn.getAttribute('data-original-text') || '';
            if (!textSpan) return;

            textSpan.textContent = originalText;
            textSpan.closest('.ig-comment-item')?.querySelector('.ig-moderation-actions')?.classList.remove('d-none');
            return;
        }

        const saveBtn = e.target.closest('.js-save-edit-btn');
        if (saveBtn) {
            const commentId = saveBtn.getAttribute('data-comment-id');
            const textSpan = saveBtn.closest('.js-comment-text');
            const newContent = textSpan?.querySelector('.js-edit-input')?.value.trim();

            if (!newContent || !commentId || !textSpan) return;
            saveBtn.disabled = true;

            try {
                const response = await fetch('/PostInteractions/EditComment', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/x-www-form-urlencoded',
                        'X-Requested-With': 'XMLHttpRequest',
                        'RequestVerificationToken': app.getCsrfToken()
                    },
                    body: `commentId=${commentId}&content=${encodeURIComponent(newContent)}`
                });

                if (response.ok) {
                    textSpan.textContent = newContent;
                    textSpan.closest('.ig-comment-item')?.querySelector('.ig-moderation-actions')?.classList.remove('d-none');
                } else {
                    alert('Error editing comment.');
                    saveBtn.disabled = false;
                }
            } catch (err) {
                console.error('Edit fail:', err);
                saveBtn.disabled = false;
            }
        }
    });
});
