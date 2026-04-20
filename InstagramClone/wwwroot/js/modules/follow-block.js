document.addEventListener('DOMContentLoaded', function () {
    const app = window.InstagramCloneApp;
    if (!app) return;

    document.addEventListener('click', async function (e) {
        const followBtn = e.target.closest('.js-follow-btn');
        if (followBtn) {
            e.preventDefault();
            e.stopPropagation();

            const userId = followBtn.getAttribute('data-user-id');
            const action = followBtn.getAttribute('data-action') || 'follow';
            if (!userId) return;

            const setFollowButtonState = (btn, status) => {
                btn.classList.remove('profile-btn-primary', 'profile-btn-secondary');

                if (status.isFollowing) {
                    btn.textContent = 'Following';
                    btn.setAttribute('data-action', 'unfollow');
                    btn.classList.add('profile-btn-secondary');
                    btn.disabled = false;
                    return;
                }

                if (status.hasPendingRequest) {
                    btn.textContent = 'Requested';
                    btn.setAttribute('data-action', 'cancel-request');
                    btn.classList.add('profile-btn-secondary');
                    btn.disabled = true;
                    return;
                }

                if (status.isFollowedBy) {
                    btn.textContent = 'Follow Back';
                    btn.setAttribute('data-action', 'follow');
                    btn.classList.add('profile-btn-primary');
                    btn.disabled = false;
                    return;
                }

                btn.textContent = 'Follow';
                btn.setAttribute('data-action', 'follow');
                btn.classList.add('profile-btn-primary');
                btn.disabled = false;
            };

            const refreshFollowStatus = async () => {
                const statusResponse = await fetch(`/Follow/GetFollowStatus?userId=${encodeURIComponent(userId)}`, {
                    method: 'GET',
                    headers: {
                        'X-Requested-With': 'XMLHttpRequest'
                    }
                });

                if (!statusResponse.ok) return false;

                const statusData = await statusResponse.json();
                if (!statusData.success) return false;

                setFollowButtonState(followBtn, statusData);

                const followersCount = document.querySelector('.js-followers-count');
                const followingCount = document.querySelector('.js-following-count');

                if (followersCount && statusData.followerCount !== undefined) {
                    followersCount.textContent = statusData.followerCount;
                }
                if (followingCount && statusData.followingCount !== undefined) {
                    followingCount.textContent = statusData.followingCount;
                }

                return true;
            };

            followBtn.disabled = true;
            try {
                let endpoint = '/Follow/Follow';
                if (action === 'unfollow' || action === 'cancel-request') {
                    endpoint = '/Follow/Unfollow';
                }

                const response = await fetch(endpoint, {
                    method: 'POST',
                    headers: {
                        'X-Requested-With': 'XMLHttpRequest',
                        'Content-Type': 'application/x-www-form-urlencoded',
                        'RequestVerificationToken': app.getCsrfToken()
                    },
                    body: `userId=${encodeURIComponent(userId)}`
                });

                if (response.ok) {
                    const data = await response.json();
                    if (!data.success) {
                        app.showToast(data.message || 'An error occurred.');
                        followBtn.disabled = false;
                        return;
                    }

                    app.showToast(data.message || 'Action completed');

                    const responseMessage = (data.message || '').toLowerCase();
                    let appliedImmediateState = false;

                    if (action === 'follow') {
                        if (responseMessage.includes('request')) {
                            setFollowButtonState(followBtn, {
                                isFollowing: false,
                                hasPendingRequest: true,
                                isFollowedBy: true
                            });
                        } else {
                            setFollowButtonState(followBtn, {
                                isFollowing: true,
                                hasPendingRequest: false,
                                isFollowedBy: true
                            });
                        }
                        appliedImmediateState = true;
                    } else if (action === 'unfollow' || action === 'cancel-request') {
                        setFollowButtonState(followBtn, {
                            isFollowing: false,
                            hasPendingRequest: false,
                            isFollowedBy: false
                        });
                        appliedImmediateState = true;
                    }

                    const hasCounters = !!document.querySelector('.js-followers-count') || !!document.querySelector('.js-following-count');
                    if (hasCounters || !appliedImmediateState) {
                        refreshFollowStatus().catch(() => {
                            if (!followBtn.disabled) {
                                followBtn.disabled = false;
                            }
                        });
                    }
                } else if (response.status === 401) {
                    window.location.href = '/Account/Login';
                } else {
                    const data = await response.json();
                    app.showToast(data.message || 'An error occurred.');
                    followBtn.disabled = false;
                }
            } catch (error) {
                console.error('Follow error:', error);
                app.showToast('An error occurred. Please try again.');
                followBtn.disabled = false;
            }

            return;
        }

        const blockBtn = e.target.closest('.js-block-btn');
        if (blockBtn) {
            const userId = blockBtn.getAttribute('data-user-id');
            const username = blockBtn.getAttribute('data-username');
            const isBlocked = blockBtn.getAttribute('data-is-blocked') === 'true';

            app.showConfirmModal({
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
                                'RequestVerificationToken': app.getCsrfToken()
                            },
                            body: `userId=${encodeURIComponent(userId)}`
                        });

                        if (response.ok) {
                            window.location.reload();
                        }
                    } catch (error) {
                        console.error('Block error:', error);
                    }
                }
            });
        }
    });

    const refreshBtn = document.querySelector('.js-refresh-suggestions');
    const suggestionsContainer = document.getElementById('suggestions-container');

    if (refreshBtn && suggestionsContainer) {
        refreshBtn.addEventListener('click', async () => {
            const icon = refreshBtn.querySelector('i');
            if (icon) icon.classList.add('bi-spin');
            refreshBtn.disabled = true;

            try {
                const response = await fetch('/Follow/GetSuggestions');
                if (response.ok) {
                    const html = await response.text();
                    suggestionsContainer.innerHTML = html;
                }
            } catch (error) {
                console.error('Refresh suggestions error:', error);
            } finally {
                if (icon) icon.classList.remove('bi-spin');
                refreshBtn.disabled = false;
            }
        });
    }
});
