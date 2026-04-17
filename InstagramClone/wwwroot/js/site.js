document.addEventListener('DOMContentLoaded', function () {
    
    // --- Utils ---
    function getCsrfToken() {
        return document.querySelector('input[name="__RequestVerificationToken"]')?.value || "";
    }

    function showConfirmModal({ title, text, confirmText, onConfirm }) {
        const modalEl = document.getElementById('igConfirmModal');
        if (!modalEl) return onConfirm && onConfirm(); // Fallback

        modalEl.querySelector('.js-modal-title').textContent = title || 'Confirm';
        modalEl.querySelector('.js-modal-text').textContent = text || 'Are you sure?';
        const confirmBtn = modalEl.querySelector('.js-modal-confirm-btn');
        confirmBtn.textContent = confirmText || 'Delete';
        
        // Remove previous listeners
        const newBtn = confirmBtn.cloneNode(true);
        confirmBtn.parentNode.replaceChild(newBtn, confirmBtn);

        const modal = new bootstrap.Modal(modalEl);
        newBtn.addEventListener('click', () => {
            modal.hide();
            if (onConfirm) onConfirm();
        });
        
        modal.show();
    }

    // --- Shared Like Logic ---
    const likingPosts = new Set();
    async function toggleLike(postId, likeBtn) {
        if (!likeBtn || likingPosts.has(postId)) return;
        likingPosts.add(postId);
        
        const heartIcon = likeBtn.querySelector('.heart-icon');
        const postElement = likeBtn.closest('.ig-post');
        const likeCountElement = postElement.querySelector('.like-count');

        try {
            const response = await fetch(`/PostInteractions/ToggleLike`, {
                method: 'POST',
                headers: { 
                    'X-Requested-With': 'XMLHttpRequest',
                    'Content-Type': 'application/x-www-form-urlencoded',
                    'RequestVerificationToken': getCsrfToken()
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

    // --- Double Click Magic ---
    document.addEventListener('dblclick', function (e) {
        const media = e.target.closest('.js-post-media');
        if (!media) return;

        const postElement = media.closest('.ig-post');
        const likeBtn = postElement.querySelector('.ig-like-btn');
        const overlayHeart = postElement.querySelector('.center-heart-overlay');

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

    // --- Like Button Click ---
    document.addEventListener('click', function (e) {
        const likeBtn = e.target.closest('.ig-like-btn');
        if (likeBtn) {
            const postId = likeBtn.getAttribute('data-post-id');
            toggleLike(postId, likeBtn);
        }
    });

    // --- Comment Logic ---
    async function submitComment(input) {
        const content = input.value.trim();
        const postId = input.getAttribute('data-post-id');
        if (!content) return;

        const btn = input.closest('.input-group').querySelector('.js-post-comment-btn');
        if (btn) btn.disabled = true;

        try {
            const response = await fetch('/PostInteractions/AddComment', {
                method: 'POST',
                headers: { 
                    'Content-Type': 'application/x-www-form-urlencoded',
                    'X-Requested-With': 'XMLHttpRequest',
                    'RequestVerificationToken': getCsrfToken()
                },
                body: `postId=${postId}&content=${encodeURIComponent(content)}`
            });

            if (response.ok) {
                const html = await response.text();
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

        showConfirmModal({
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
                            'RequestVerificationToken': getCsrfToken()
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

    // --- SignalR Connection ---
    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/notificationHub")
        .withAutomaticReconnect()
        .build();

    connection.on("UpdateLikeCount", (postId, count) => {
        const post = document.querySelector(`.ig-post .ig-like-btn[data-post-id="${postId}"]`)?.closest('.ig-post');
        if (post) {
            const countEl = post.querySelector('.like-count');
            if (countEl) {
                countEl.textContent = count;
                countEl.classList.add('animate-in');
                setTimeout(() => countEl.classList.remove('animate-in'), 300);
            }
        }
    });

    connection.on("ReceiveNewComment", (postId, html, count) => {
        const list = document.getElementById(`comments-list-${postId}`);
        if (list) {
            // Parse HTML to get the ID correctly
            const tempDiv = document.createElement('div');
            tempDiv.innerHTML = html.trim();
            const newCommentEl = tempDiv.firstElementChild;
            const commentId = newCommentEl?.id;

            // Only add if it's not already there
            if (commentId && !document.getElementById(commentId)) {
                list.insertAdjacentElement('afterbegin', newCommentEl);
                newCommentEl.classList.add('animate-in');
            }
        }
        const countBadge = document.querySelector(`.js-comment-count-${postId}`);
        if (countBadge) countBadge.textContent = count;
    });

    connection.on("CommentDeleted", (postId, commentId, count) => {
        const commentEl = document.getElementById(`comment-${commentId}`);
        if (commentEl) {
            commentEl.classList.add('animate-out');
            setTimeout(() => commentEl.remove(), 300);
        }
        const countBadge = document.querySelector(`.js-comment-count-${postId}`);
        if (countBadge) countBadge.textContent = count;
    });

    connection.on("CommentEdited", (commentId, content) => {
        const commentEl = document.getElementById(`comment-${commentId}`);
        if (commentEl) {
            const textEl = commentEl.querySelector('.js-comment-text');
            if (textEl) {
                textEl.textContent = content;
                textEl.closest('.ig-comment-item').classList.add('bg-light');
                setTimeout(() => textEl.closest('.ig-comment-item').classList.remove('bg-light'), 1000);
            }
        }
    });

    function showToast(message) {
        const toastEl = document.getElementById('liveToast');
        const toastMsg = document.getElementById('toastMessage');
        if (toastEl && toastMsg && message) {
            toastMsg.textContent = message;
            const toast = bootstrap.Toast.getOrCreateInstance(toastEl);
            toast.show();
        }
    }

    connection.on("NotifyNewNotification", (message) => {
        const badge = document.querySelector('.notification-badge');
        if (badge) {
            let current = parseInt(badge.textContent) || 0;
            badge.textContent = current + 1;
            badge.style.display = 'flex';
            badge.animate([{ transform: 'scale(1)' }, { transform: 'scale(1.3)' }, { transform: 'scale(1)' }], { duration: 300 });
        }
        showToast(message);
    });

    connection.start().catch(err => console.error(err.toString()));

    // --- Events ---
    document.addEventListener('input', (e) => {
        if (e.target.classList.contains('js-comment-input')) {
            const btn = e.target.closest('.input-group').querySelector('.js-post-comment-btn');
            if (btn) btn.disabled = e.target.value.trim().length === 0;
        }
    });

    document.addEventListener('click', async (e) => {
        const emoji = e.target.closest('.js-emoji');
        if (emoji) {
             const picker = emoji.closest('.ig-emoji-picker');
             const input = picker.nextElementSibling.querySelector('.js-comment-input');
             const btn = picker.nextElementSibling.querySelector('.js-post-comment-btn');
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
                const btn = input.closest('.input-group').querySelector('.js-post-comment-btn');
                if (btn) btn.disabled = false;
                
                // Scroll to input if needed
                input.scrollIntoView({ behavior: 'smooth', block: 'center' });
            }
            return;
        }

        const commentBtn = e.target.closest('.js-post-comment-btn');
        if (commentBtn) {
            const input = commentBtn.closest('.input-group').querySelector('.js-comment-input');
            if (input) submitComment(input);
        }

        const deleteBtn = e.target.closest('.js-delete-comment-btn');
        if (deleteBtn) {
            deleteComment(deleteBtn);
        }

        const editBtn = e.target.closest('.js-edit-comment-btn');
        if (editBtn) {
            const commentId = editBtn.getAttribute('data-comment-id');
            const commentItem = editBtn.closest('.ig-comment-item');
            const textSpan = commentItem.querySelector('.js-comment-text');
            const originalText = textSpan.textContent.trim();

            // Transform into input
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
            input.focus();
            input.setSelectionRange(input.value.length, input.value.length);
            
            commentItem.querySelector('.ig-moderation-actions').classList.add('d-none');
        }

        const cancelBtn = e.target.closest('.js-cancel-edit-btn');
        if (cancelBtn) {
            const textSpan = cancelBtn.closest('.js-comment-text');
            const originalText = cancelBtn.getAttribute('data-original-text');
            textSpan.textContent = originalText;
            textSpan.closest('.ig-comment-item').querySelector('.ig-moderation-actions').classList.remove('d-none');
        }

        const saveBtn = e.target.closest('.js-save-edit-btn');
        if (saveBtn) {
            const commentId = saveBtn.getAttribute('data-comment-id');
            const textSpan = saveBtn.closest('.js-comment-text');
            const newContent = textSpan.querySelector('.js-edit-input').value.trim();

            if (!newContent) return;
            saveBtn.disabled = true;

            try {
                const response = await fetch('/PostInteractions/EditComment', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/x-www-form-urlencoded',
                        'X-Requested-With': 'XMLHttpRequest',
                        'RequestVerificationToken': getCsrfToken()
                    },
                    body: `commentId=${commentId}&content=${encodeURIComponent(newContent)}`
                });

                if (response.ok) {
                    textSpan.textContent = newContent;
                    textSpan.closest('.ig-comment-item').querySelector('.ig-moderation-actions').classList.remove('d-none');
                } else {
                    alert("Error editing comment.");
                    saveBtn.disabled = false;
                }
            } catch (err) {
                console.error("Edit fail:", err);
                saveBtn.disabled = false;
            }
        }

        const followBtn = e.target.closest('.js-follow-btn');
        if (followBtn) {
            const userId = followBtn.getAttribute('data-user-id');
            if (!userId) return;

            followBtn.disabled = true;
            try {
                const response = await fetch('/Follow/ToggleFollow', {
                    method: 'POST',
                    headers: {
                        'X-Requested-With': 'XMLHttpRequest',
                        'Content-Type': 'application/x-www-form-urlencoded',
                        'RequestVerificationToken': getCsrfToken()
                    },
                    body: `userId=${encodeURIComponent(userId)}`
                });

                if (response.ok) {
                    const data = await response.json();
                    const isFollowingNow = data.isFollowing;
                    
                    // Handle Profile Page Button
                    if (followBtn.classList.contains('profile-btn')) {
                        followBtn.textContent = isFollowingNow ? "Unfollow" : "Follow";
                        followBtn.classList.toggle('profile-btn-secondary', isFollowingNow);
                        followBtn.classList.toggle('profile-btn-primary', !isFollowingNow);
                    }
                    
                    // Handle Sidebar/Generic Button
                    if (followBtn.classList.contains('btn-follow-link')) {
                        followBtn.textContent = isFollowingNow ? "Following" : "Follow";
                        followBtn.classList.toggle('following', isFollowingNow);
                    }

                    const followersCount = document.querySelector('.js-followers-count');
                    const followingCount = document.querySelector('.js-following-count');
                    
                    if (followersCount && data.targetFollowerCount !== undefined) {
                        followersCount.textContent = data.targetFollowerCount;
                    }
                    if (followingCount && data.targetFollowingCount !== undefined) {
                        followingCount.textContent = data.targetFollowingCount;
                    }
                } else if (response.status === 401) {
                    showToast("Please log in to follow users.");
                } else {
                    const data = await response.json();
                    showToast(data.message || "An error occurred.");
                }
            } catch (error) {
                console.error("Follow error:", error);
            } finally {
                followBtn.disabled = false;
            }
        }

        const blockBtn = e.target.closest('.js-block-btn');
        if (blockBtn) {
            const userId = blockBtn.getAttribute('data-user-id');
            const username = blockBtn.getAttribute('data-username');
            const isBlocked = blockBtn.getAttribute('data-is-blocked') === 'true';

            showConfirmModal({
                title: isBlocked ? `Unblock ${username}?` : `Block ${username}?`,
                text: isBlocked 
                    ? `They will be able to see your profile and posts on Instagram. Instagram won't let them know you unblocked them.` 
                    : `They won't be able to find your profile, posts or story on Instagram. Instagram won't let them know you blocked them.`,
                confirmText: isBlocked ? 'Unblock' : 'Block',
                onConfirm: async () => {
                    try {
                        const response = await fetch('/Block/ToggleBlock', {
                            method: 'POST',
                            headers: {
                                'X-Requested-With': 'XMLHttpRequest',
                                'Content-Type': 'application/x-www-form-urlencoded',
                                'RequestVerificationToken': getCsrfToken()
                            },
                            body: `userId=${encodeURIComponent(userId)}`
                        });

                        if (response.ok) {
                            window.location.reload(); // Reload for now to apply content filtering
                        }
                    } catch (error) {
                        console.error("Block error:", error);
                    }
                }
            });
        }
    });

    // --- Suggested Users Refresh ---
    const refreshBtn = document.querySelector('.js-refresh-suggestions');
    const suggestionsContainer = document.getElementById('suggestions-container');

    if (refreshBtn && suggestionsContainer) {
        refreshBtn.addEventListener('click', async () => {
            const icon = refreshBtn.querySelector('i');
            icon.classList.add('bi-spin'); // Optional: add rotation animation
            refreshBtn.disabled = true;

            try {
                const response = await fetch('/Follow/GetSuggestions');
                if (response.ok) {
                    const html = await response.text();
                    suggestionsContainer.innerHTML = html;
                }
            } catch (error) {
                console.error("Refresh suggestions error:", error);
            } finally {
                icon.classList.remove('bi-spin');
                refreshBtn.disabled = false;
            }
        });
    }

    document.addEventListener('keydown', (e) => {
        if (e.target.classList.contains('js-comment-input') && e.key === 'Enter') {
            submitComment(e.target);
        }
        if (e.target.classList.contains('js-edit-input') && e.key === 'Enter') {
            const saveBtn = e.target.closest('.js-comment-text').querySelector('.js-save-edit-btn');
            if (saveBtn) saveBtn.click();
        }
        if (e.target.classList.contains('js-edit-input') && e.key === 'Escape') {
            const cancelBtn = e.target.closest('.js-comment-text').querySelector('.js-cancel-edit-btn');
            if (cancelBtn) cancelBtn.click();
        }
    });

    // --- Deep Linking & Highlights ---
    const hash = window.location.hash;
    if (hash && hash.startsWith('#post-')) {
        const postId = hash.split('-')[1];
        const postEl = document.getElementById(`post-${postId}`);
        if (postEl) {
            postEl.scrollIntoView({ behavior: 'smooth', block: 'center' });
            postEl.classList.add('highlight-pulse');
            setTimeout(() => postEl.classList.remove('highlight-pulse'), 2000);
        }
    }
});
