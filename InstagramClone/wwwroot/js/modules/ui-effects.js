document.addEventListener('DOMContentLoaded', function () {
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
