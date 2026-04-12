document.addEventListener('DOMContentLoaded', function () {
    
    // --- Utils ---
    function getCsrfToken() {
        return document.querySelector('input[name="__RequestVerificationToken"]')?.value || "";
    }

    // --- Shared Like Logic ---
    async function toggleLike(postId, likeBtn) {
        if (!likeBtn) return;
        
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

    // 1. Enable/Disable Post button
    document.addEventListener('input', function (e) {
        if (e.target.classList.contains('js-comment-input')) {
            const btn = e.target.closest('.input-group').querySelector('.js-post-comment-btn');
            if (btn) btn.disabled = e.target.value.trim().length === 0;
        }
    });

    // 2. Submit Comment Function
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
                const data = await response.json();
                const list = document.getElementById(`comments-list-${postId}`);
                if (list) {
                    const commentHtml = `
                        <div class="ig-comment-item mb-1" style="font-size: 0.9rem;">
                            <strong>${data.userName}</strong> ${data.content}
                        </div>`;
                    list.insertAdjacentHTML('beforeend', commentHtml);
                }
                input.value = '';
            } else {
                const errText = await response.text();
                console.error('Server error:', errText);
            }
        } catch (error) {
            console.error('AJAX error:', error);
        } finally {
            if (btn) btn.disabled = input.value.trim().length === 0;
        }
    }

    // 3. Comment Click or Enter
    document.addEventListener('click', function (e) {
        const btn = e.target.closest('.js-post-comment-btn');
        if (btn) {
            const input = btn.closest('.input-group').querySelector('.js-comment-input');
            if (input) submitComment(input);
        }
    });

    document.addEventListener('keydown', function (e) {
        if (e.target.classList.contains('js-comment-input') && e.key === 'Enter') {
            submitComment(e.target);
        }
    });
});
