document.addEventListener('DOMContentLoaded', () => {
    const modalBody = document.getElementById('likedUsersModalBody');
    const likesModal = document.getElementById('likedUsersModal');
    if (!modalBody || !likesModal) return;

    document.addEventListener('click', async (event) => {
        const trigger = event.target.closest('.js-open-likes-modal');
        if (!trigger) return;

        const postId = trigger.getAttribute('data-post-id');
        if (!postId) return;

        modalBody.innerHTML = '<div class="ig-likes-loading">Loading likes...</div>';

        try {
            const response = await fetch(`/Post/Likes/${postId}`, {
                headers: { 'X-Requested-With': 'XMLHttpRequest' }
            });

            if (!response.ok) {
                modalBody.innerHTML = '<div class="ig-likes-empty"><p>Unable to load likes.</p></div>';
                return;
            }

            modalBody.innerHTML = await response.text();
        } catch (error) {
            console.error('Load likes error:', error);
            modalBody.innerHTML = '<div class="ig-likes-empty"><p>Unable to load likes.</p></div>';
        }
    });
});
