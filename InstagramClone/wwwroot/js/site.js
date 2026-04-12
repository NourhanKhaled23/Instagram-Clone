document.addEventListener('DOMContentLoaded', function () {
    
    // Shared Like Function logic
    async function toggleLike(postId, likeBtn) {
        if (!likeBtn) return;
        
        const heartIcon = likeBtn.querySelector('.heart-icon');
        const postElement = likeBtn.closest('.ig-post');
        const likeCountElement = postElement.querySelector('.like-count');

        try {
            const response = await fetch(`/PostInteractions/ToggleLike?postId=${postId}`, {
                method: 'POST',
                headers: { 'X-Requested-With': 'XMLHttpRequest' }
            });

            if (response.ok) {
                const data = await response.json();
                
                // Toggle classes and icons
                if (data.liked) {
                    likeBtn.classList.add('liked');
                    heartIcon.classList.replace('bi-heart', 'bi-heart-fill');
                } else {
                    likeBtn.classList.remove('liked');
                    heartIcon.classList.replace('bi-heart-fill', 'bi-heart');
                }

                if (likeCountElement) likeCountElement.textContent = data.count;
                return data.liked;
            }
        } catch (error) {
            console.error('Like toggle failed:', error);
        }
        return null;
    }

    // 1. Click on Like Button
    document.addEventListener('click', function (e) {
        const likeBtn = e.target.closest('.ig-like-btn');
        if (!likeBtn) return;
        
        const postId = likeBtn.getAttribute('data-post-id');
        toggleLike(postId, likeBtn);
    });

    // 2. Double Click on Media (Instagram Style)
    document.addEventListener('dblclick', async function (e) {
        const media = e.target.closest('.js-post-media');
        if (!media) return;

        const postElement = media.closest('.ig-post');
        const likeBtn = postElement.querySelector('.ig-like-btn');
        const postId = likeBtn.getAttribute('data-post-id');
        const overlayHeart = postElement.querySelector('.center-heart-overlay');

        // Trigger animation
        overlayHeart.classList.remove('animate');
        void overlayHeart.offsetWidth; // Force reflow
        overlayHeart.classList.add('animate');

        // If not already liked, toggle it
        if (!likeBtn.classList.contains('liked')) {
            await toggleLike(postId, likeBtn);
        }
    });

});
