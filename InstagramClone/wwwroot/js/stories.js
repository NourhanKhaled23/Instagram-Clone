const storyViewer = {
    stories: [], storyIndex: 0, userIndex: 0, users: [], timer: null, isOpen: false,
    init() { this.fetchStories(); this.bindEvents(); storyCreator.init(); },
    bindEvents() {
        $('#closeStoryBtn').on('click', () => this.close());
        $('#navPrev').on('click', () => this.prev());
        $('#navNext').on('click', () => this.next());
        $('#storyViewsBtn').on('click', () => this.openInsights());
        $('#btnCloseInsights').on('click', () => this.closeInsights());
        
        // Options & Edit
        $('#storyOptionsBtn').on('click', () => this.showOptions());
        $('#btnCancelOptions').on('click', () => this.hideOptions());
        $('#btnAddMoreStoryOption').on('click', () => { this.hideOptions(); this.close(); storyCreator.show(); });
        $('#btnEditStoryOption').on('click', () => this.openEditModal());
        $('#btnCancelEditStory').on('click', () => this.closeEditModal());
        $('#btnSaveEditStory').on('click', () => this.saveEdit());
        $('#btnDeleteStoryOption').on('click', () => this.deleteStory());
        $('#btnConfirmDeleteStory').on('click', () => this.confirmDelete());
        $('#btnCancelDeleteStory').on('click', () => this.cancelDelete());

        // Edit live preview bindings
        $('#editCaptionInput').on('input', (e) => { $('#editCaptionOverlayDisplay').text($(e.target).val()).toggle(!!$(e.target).val()); });
        $('#editTextInput').on('input', (e) => { const text = $(e.target).val(); $('#editTextPreviewDisplay').text(text); this.updateEditCharCounter(text.length); });
        
        this.setupColorPresets('#editBgColPresets', '#editBgColorInput', '#editTextPreviewArea', 'background-color');
        this.setupColorPresets('#editTextColPresets', '#editTextColorInput', '#editTextPreviewArea', 'color');
        // Keyboard navigation
        $(document).on('keydown', (e) => {
            if (!this.isOpen) return;
            if (e.key === 'ArrowRight') this.next();
            if (e.key === 'ArrowLeft') this.prev();
            if (e.key === 'Escape') this.close();
        });

        // Pause on hold
        $('#storyContent').on('mousedown touchstart', () => { this.paused = true; });
        $('#storyContent').on('mouseup touchend', () => { this.paused = false; });

        // Swipe Detection
        let touchStartX = 0;
        $('#storyViewer').on('touchstart', (e) => { touchStartX = e.changedTouches[0].screenX; });
        $('#storyViewer').on('touchend', (e) => {
            const touchEndX = e.changedTouches[0].screenX;
            const diff = touchStartX - touchEndX;
            if (Math.abs(diff) > 50) {
                if (diff > 0) this.next(); // Swipe Left -> Next
                else this.prev(); // Swipe Right -> Prev
            }
        });

        // Auto-refresh story bar every 5 minutes
        setInterval(() => { if (!this.isOpen) this.fetchStories(); }, 5 * 60 * 1000);

        // SignalR Real-time update
        if (typeof connection !== 'undefined') {
            connection.on("StoryPosted", (userId) => {
                console.log("New story posted by user:", userId);
                if (!this.isOpen) this.fetchStories();
            });
        }
    },
    setupColorPresets(containerId, inputId, previewId, property) {
        $(`${containerId} .color-preset`).on('click', function() {
            const color = $(this).data('color');
            $(this).siblings().removeClass('active');
            $(this).addClass('active');
            $(inputId).val(color);
            if (previewId) $(previewId).css(property, color);
        });
    },
    paused: false,
    showOptions() { 
        this.clearTimer(); 
        $('#storyOptionsSheet').show().addClass('open'); 
    },
    hideOptions() { 
        $('#storyOptionsSheet').removeClass('open');
        setTimeout(() => $('#storyOptionsSheet').hide(), 300);
        if (this.isOpen) {
            const story = this.stories[this.storyIndex];
            if (story) this.startTimer(story);
        }
    },
    updateEditCharCounter(len) { const counter = $('#editCharCounter'); counter.text(`${len} / 200`).css('color', len >= 180 ? '#ed4956' : '#8e8e8e'); },
    deleteStory() {
        this.hideOptions();
        this.clearTimer();
        $('#deleteStoryConfirmModal').fadeIn(200).css('display', 'flex');
    },
    confirmDelete() {
        const story = this.stories[this.storyIndex];
        const token = $('input[name="__RequestVerificationToken"]').val();
        
        $('#btnConfirmDeleteStory').prop('disabled', true).text('Deleting...');

        $.ajax({
            url: `/stories/${story.storyId}`, type: 'DELETE',
            headers: { 'RequestVerificationToken': token },
            success: (data) => {
                $('#deleteStoryConfirmModal').fadeOut(200);
                if (data.hasMore) {
                    this.fetchStories(); // Refetch to get updated list
                    this.stories.splice(this.storyIndex, 1);
                    if (this.storyIndex >= this.stories.length) this.storyIndex = this.stories.length - 1;
                    this.showCurrent();
                } else {
                    this.close();
                    this.fetchStories();
                }
            },
            error: (err) => { 
                alert('Could not delete story. Try again.'); 
                $('#deleteStoryConfirmModal').fadeOut(200);
                this.startTimer(story); 
            },
            complete: () => { $('#btnConfirmDeleteStory').prop('disabled', false).text('Delete'); }
        });
    },
    cancelDelete() {
        $('#deleteStoryConfirmModal').fadeOut(200);
        if (this.isOpen) this.startTimer(this.stories[this.storyIndex]);
    },
    openEditModal() {
        this.hideOptions();
        this.clearTimer();
        const story = this.stories[this.storyIndex];
        
        $('.story-section').removeClass('active');
        if (story.storyType === 'image') {
            $('#editImageStorySection').addClass('active');
            $('#editPreviewImg').attr('src', story.mediaUrl);
            $('#editCaptionInput').val(story.textContent || '');
            $('#editCaptionOverlayDisplay').text(story.textContent || '').toggle(!!story.textContent);
        } else {
            $('#editTextStorySection').addClass('active');
            $('#editTextInput').val(story.textContent || '');
            $('#editTextPreviewDisplay').text(story.textContent || '');
            $('#editBgColorInput').val(story.bgColor || '#000000');
            $('#editTextColorInput').val(story.textColor || '#ffffff');
            $('#editTextPreviewArea').css('background-color', story.bgColor || '#000000').css('color', story.textColor || '#ffffff');
            this.updateEditCharCounter(story.textContent ? story.textContent.length : 0);
            
            // Sync presets
            this.syncPresets('#editBgColPresets', story.bgColor || '#000000');
            this.syncPresets('#editTextColPresets', story.textColor || '#ffffff');
        }
        
        $('#editStoryModal').fadeIn(200).css('display', 'flex');
    },
    syncPresets(containerId, color) {
        $(containerId).find('.color-preset').removeClass('active');
        $(containerId).find(`.color-preset[data-color="${color}"]`).addClass('active');
    },
    closeEditModal() {
        $('#editStoryModal').fadeOut(200);
        if (this.isOpen) this.startTimer(this.stories[this.storyIndex]);
    },
    saveEdit() {
        const story = this.stories[this.storyIndex];
        const formData = new FormData();
        
        if (story.storyType === 'image') {
            formData.append('CaptionOverlay', $('#editCaptionInput').val());
        } else {
            const text = $('#editTextInput').val();
            if (!text) return;
            formData.append('TextContent', text);
            formData.append('BgColor', $('#editBgColorInput').val());
            formData.append('TextColor', $('#editTextColorInput').val());
        }
        
        const token = $('input[name="__RequestVerificationToken"]').val();
        $('#btnSaveEditStory').prop('disabled', true).text('Saving...');
        
        $.ajax({
            url: `/stories/${story.storyId}`, type: 'PATCH', data: formData, processData: false, contentType: false,
            headers: { 'RequestVerificationToken': token },
            success: () => {
                // Update local model
                if (story.storyType === 'image') {
                    story.textContent = $('#editCaptionInput').val();
                } else {
                    story.textContent = $('#editTextInput').val();
                    story.bgColor = $('#editBgColorInput').val();
                    story.textColor = $('#editTextColorInput').val();
                }
                story.isEdited = true;
                
                this.closeEditModal();
                this.showCurrent(); // re-render
            },
            error: (err) => { alert('Error updating story'); },
            complete: () => { $('#btnSaveEditStory').prop('disabled', false).text('Save'); }
        });
    },
    fetchStories() {
        const cached = sessionStorage.getItem('ig_stories_cache');
        if (cached) {
            try { this.renderStoryBar(JSON.parse(cached)); } catch(e) {}
        }
        $.get('/stories/GetFeedStories', (data) => { 
            sessionStorage.setItem('ig_stories_cache', JSON.stringify(data));
            this.renderStoryBar(data); 
        });
    },
    renderStoryBar(usersWithStories) {
        this.users = usersWithStories;
        const container = $('#story-bar-container');
        const currentUserId = $('body').data('current-user-id');
        let html = '<div class="story-bar-scroll"><div class="story-bar-items">';
        
        const getAvatarContent = (url, name) => {
            const initial = (name || '?').charAt(0).toUpperCase();
            if (url && url !== '') {
                return `
                    <img src="${url}" class="story-avatar-img" onerror="this.style.display='none'; this.nextElementSibling.style.display='flex';" />
                    <div class="story-avatar-initials" style="display: none;">${initial}</div>
                `;
            }
            return `<div class="story-avatar-initials">${initial}</div>`;
        };

        if (currentUserId) {
            const currentUserData = usersWithStories.find(u => {
                const uid = String(u.userId || u.UserId || u.userID || u.UserID || "").toLowerCase();
                return uid === String(currentUserId).toLowerCase();
            });
            const ownRingClass = currentUserData && currentUserData.stories.some(s => !s.hasSeen) ? 'story-ring-active' : (currentUserData ? 'story-ring-seen' : 'no-ring');
            
            html += `
                <div class="story-item add-story-item">
                    <div class="story-avatar-wrapper ${ownRingClass}" onclick="${currentUserData ? `storyViewer.open('${currentUserId}')` : 'storyCreator.show()'}">
                        ${getAvatarContent($('body').data('current-user-avatar'), $('body').data('current-user-name') || 'You')}
                        <div class="add-story-btn-overlay" onclick="event.stopPropagation(); storyCreator.show()">+</div>
                    </div>
                    <span class="story-username">Your story</span>
                </div>
            `;
        } else {
            html += `
                <div class="story-item guest-welcome-item" onclick="window.location.href='/Account/Login'">
                    <div class="story-avatar-wrapper guest-ring">
                        <div class="guest-avatar-icon"><i class="bi bi-person-plus"></i></div>
                    </div>
                    <span class="story-username">Join Us</span>
                </div>
            `;
        }

        usersWithStories.forEach(user => {
            const userId = user.userId || user.UserId || user.userID || user.UserID;
            if (currentUserId && userId === currentUserId) return;
            
            const hasUnseen = user.stories.some(s => !s.hasSeen);
            const ringClass = hasUnseen ? 'story-ring-active' : 'story-ring-seen';
            
            html += `
                <div class="story-item" onclick="storyViewer.open('${userId}')">
                    <div class="story-avatar-wrapper ${ringClass}">
                        ${getAvatarContent(user.avatarUrl, user.username)}
                    </div>
                    <span class="story-username">${user.username}</span>
                </div>`;
        });

        if (!currentUserId && usersWithStories.length > 0) {
            // Add a "Sign In" at the end for guests
            html += `
                <div class="story-item" onclick="window.location.href='/Account/Login'">
                    <div class="story-avatar-wrapper no-ring guest-more"><i class="bi bi-arrow-right-short"></i></div>
                    <span class="story-username">Log In</span>
                </div>
            `;
        } else if (!currentUserId && usersWithStories.length === 0) {
             // No public stories? Show placeholders or a specific guest message
             html += `
                <div class="story-item" onclick="window.location.href='/Account/Login'">
                    <div class="story-avatar-wrapper guest-ring"><div class="guest-avatar-icon"><i class="bi bi-stars"></i></div></div>
                    <span class="story-username">Explore</span>
                </div>
                <div class="story-item" onclick="window.location.href='/Account/Login'">
                    <div class="story-avatar-wrapper guest-ring"><div class="guest-avatar-icon"><i class="bi bi-people"></i></div></div>
                    <span class="story-username">Community</span>
                </div>
             `;
        }

        html += '</div></div>';
        container.html(html);
    },
    open(userId) {
        // 1. Safety check
        if (!this.users || this.users.length === 0) {
            console.warn("Stories not loaded yet, retrying fetch...");
            this.fetchStories();
            return;
        }

        const searchId = String(userId || "").toLowerCase();
        
        // 2. Try to find user by ID (Case-insensitive)
        this.userIndex = this.users.findIndex(u => {
            const uid = String(u.userId || u.UserId || u.userID || u.UserID || "").toLowerCase();
            return uid === searchId && uid !== "";
        });

        // 3. Fallback: Try to find by Username (if userId was actually a username)
        if (this.userIndex === -1) {
            this.userIndex = this.users.findIndex(u => 
                String(u.username || "").toLowerCase() === searchId
            );
        }

        // 4. Critical Failure Fallback: Just open the first available user if clicking "Your Story"
        if (this.userIndex === -1 && (searchId === "your story" || searchId === "" || searchId === "undefined")) {
            const currentUserId = String($('body').data('current-user-id') || "").toLowerCase();
            this.userIndex = this.users.findIndex(u => 
                String(u.userId || u.UserId || "").toLowerCase() === currentUserId
            );
        }

        // If STILL not found, open the first one so the user isn't stuck
        if (this.userIndex === -1) {
            console.error("Could not find user for story:", userId);
            this.userIndex = 0; 
        }

        const user = this.users[this.userIndex];
        this.stories = user.stories || [];
        
        if (this.stories.length === 0) {
            console.warn("User has no active stories");
            return;
        }

        // Find first unseen or default to first
        this.storyIndex = this.stories.findIndex(s => !s.hasSeen);
        if (this.storyIndex === -1) this.storyIndex = 0;
        
        $('#storyViewer').css('display', 'flex').show();
        $('body').css('overflow', 'hidden');
        this.isOpen = true; 
        this.showCurrent();
    },
    close() { 
        this.isOpen = false; 
        this.clearTimer(); 
        $('#storyViewer').hide(); 
        $('body').css('overflow', ''); 
        this.closeInsights(); 
        $('#storyOptionsSheet').removeClass('open').hide();
        $('#editStoryModal').hide();
        $('#deleteStoryConfirmModal').hide();
        this.fetchStories(); 
    },
    showCurrent() {
        this.closeInsights(); // Ensure panel is closed when switching
        const story = this.stories[this.storyIndex];
        if (!story) { this.close(); return; }
        this.updateHeader(story); this.updateContent(story); this.updateProgressBars(); this.startTimer(story);
        
        const currentUserId = $('body').data('current-user-id');
        const user = this.users[this.userIndex];
        const isOwner = (user.userId || user.UserId || user.userID || user.UserID) === currentUserId;
        
        if (isOwner) {
            $('#storyViewsBtn').show();
            $('#storyReactionBar').hide();
            $('#storyOptionsBtn').show();
            $('#storyViewsCount').text(`${story.viewCount || 0} Views`);
        } else {
            $('#storyViewsBtn').hide();
            $('#storyOptionsBtn').hide();
            $('#storyReactionBar').show();
            if (currentUserId) {
                $.post('/stories/MarkAsSeen', { storyId: story.storyId });
            }
        }
    },
    react(emoji) {
        const story = this.stories[this.storyIndex];
        if (!story) return;
        
        // Show floating emoji animation
        this.spawnFlyingEmoji(emoji);
        
        const currentUserId = $('body').data('current-user-id');
        if (!currentUserId) {
            if (confirm('Log in to react to stories?')) {
                window.location.href = '/Account/Login';
            }
            return;
        }

        // Send to backend
        $.post('/stories/React', { storyId: story.storyId, emoji: emoji });
    },
    updateHeader(story) {
        const user = this.users[this.userIndex];
        const isOwner = (user.userId || user.UserId || user.userID || user.UserID) === $('body').data('current-user-id');
        
        const avatarWrapper = $('#posterAvatarWrapper');
        if (user.avatarUrl && user.avatarUrl !== '') {
            avatarWrapper.html(`<img src="${user.avatarUrl}" class="story-poster-avatar" />`);
        } else {
            const initial = (user.username || '?').charAt(0).toUpperCase();
            avatarWrapper.html(`<div class="story-poster-avatar initials-mode">${initial}</div>`);
        }

        $('#posterName').text(user.username);
        $('#storyTimeAgo').text(isOwner ? story.timeAgo : story.timeLeft);
        
        if (story.isEdited) {
            $('#storyEditedLabel').show();
        } else {
            $('#storyEditedLabel').hide();
        }
    },
    updateContent(story) {
        // Clear previous
        $('#storyImage').hide().attr('src', '');
        $('#storyImageCaption').hide().text('');
        $('#storyTextCard').hide();

        if (story.storyType === 'image') {
            $('#storyImage').attr('src', story.mediaUrl).show();
            if (story.textContent) {
                $('#storyImageCaption').text(story.textContent).show();
            }
        } else {
            $('#storyTextCard').show().css('background-color', story.bgColor || '#000').css('color', story.textColor || '#fff');
            $('#storyTextContent').text(story.textContent);
        }
    },
    DURATION_IMAGE: 5000,
    DURATION_TEXT: 3000,
    startTime: null,
    elapsed: 0,
    updateProgressBars() {
        const container = $('#progressBars'); container.empty();
        this.stories.forEach((_, i) => {
            const segment = $('<div class="progress-segment"></div>');
            const fill = $(`<div class="progress-fill" id="pf-${i}"></div>`);
            if (i < this.storyIndex) fill.css('width', '100%');
            segment.append(fill); container.append(segment);
        });
    },
    startTimer(story) {
        this.clearTimer();
        const duration = story.storyType === 'image' ? this.DURATION_IMAGE : this.DURATION_TEXT;
        const fill = $(`#pf-${this.storyIndex}`);
        this.startTime = performance.now();
        this.elapsed = 0;

        const animate = (now) => {
            if (!this.isOpen) return;
            if (this.paused) {
                this.startTime = now - this.elapsed; // Shift start time to account for pause
                this.timer = requestAnimationFrame(animate);
                return;
            }
            this.elapsed = now - this.startTime;
            const pct = Math.min((this.elapsed / duration) * 100, 100);
            fill.css('width', `${pct}%`);

            if (this.elapsed >= duration) {
                fill.css('width', '100%');
                this.next();
            } else {
                this.timer = requestAnimationFrame(animate);
            }
        };
        this.timer = requestAnimationFrame(animate);
    },
    clearTimer() {
        if (this.timer) {
            cancelAnimationFrame(this.timer);
            this.timer = null;
        }
    },
    openInsights() {
        this.clearTimer(); // Pause story
        
        const story = this.stories[this.storyIndex];
        
        // Render reactions
        const reactionsContainer = $('#insightsReactions');
        reactionsContainer.empty();
        if (story.reactions && story.reactions.length > 0) {
            story.reactions.forEach(r => {
                reactionsContainer.append(`<span class="reaction-badge">${r.emoji} ${r.count}</span>`);
            });
        } else {
            reactionsContainer.append('<span class="text-secondary small">No reactions yet</span>');
        }

        // Render viewers
        const viewersContainer = $('#insightsViewersList');
        viewersContainer.empty();
        if (story.viewers && story.viewers.length > 0) {
            story.viewers.forEach(v => {
                const timeAgo = new Date(v.viewedAt).toLocaleTimeString([], {hour: '2-digit', minute:'2-digit'}); // simple format
                viewersContainer.append(`
                    <div class="viewer-item">
                        <img src="${v.avatarUrl || '/images/default-avatar.png'}" class="viewer-avatar" />
                        <div class="viewer-info">
                            <span class="viewer-name">${v.username}</span>
                            <span class="viewer-time">${timeAgo}</span>
                        </div>
                    </div>
                `);
            });
        } else {
            viewersContainer.append('<div class="text-center p-3 text-secondary">No views yet</div>');
        }

        $('#storyInsightsPanel').addClass('open');
    },
    closeInsights() {
        $('#storyInsightsPanel').removeClass('open');
        if (this.isOpen) {
            const story = this.stories[this.storyIndex];
            if (story) this.startTimer(story); // Resume
        }
    },
    next() {
        if (this.storyIndex < this.stories.length - 1) { 
            this.storyIndex++; 
            this.showCurrent(); 
            this.triggerHapticFeedback('next'); 
        }
        else if (this.userIndex < this.users.length - 1) { 
            this.userIndex++; 
            this.stories = this.users[this.userIndex].stories; 
            this.storyIndex = 0; 
            this.showCurrent(); 
            this.triggerHapticFeedback('next'); // Added feedback for user swap
        }
        else { this.close(); }
    },
    prev() {
        if (this.storyIndex > 0) { 
            this.storyIndex--; 
            this.showCurrent(); 
            this.triggerHapticFeedback('prev'); 
        }
        else if (this.userIndex > 0) { 
            this.userIndex--; 
            this.stories = this.users[this.userIndex].stories; 
            this.storyIndex = this.stories.length - 1; 
            this.showCurrent(); 
            this.triggerHapticFeedback('prev'); // Added feedback for user swap
        }
        else { this.storyIndex = 0; this.showCurrent(); }
    },
    triggerHapticFeedback(dir) {
        const zone = dir === 'next' ? $('#navNext') : $('#navPrev');
        zone.css('background', 'rgba(255,255,255,0.05)').stop(true, true).fadeOut(100).fadeIn(100, () => zone.css('background', 'transparent'));
    },
    spawnFlyingEmoji(emoji) {
        const x = Math.random() * 60 + 20;
        const $el = $(`<div class="flying-emoji" style="left: ${x}%">${emoji}</div>`);
        $('body').append($el);
        setTimeout(() => $el.remove(), 1600);
    }
};

const storyCreator = {
    currentType: 'image', selectedFile: null,
    init() { this.bindEvents(); },
    bindEvents() {
        $('.tab-btn').on('click', (e) => { this.switchType($(e.currentTarget).data('type')); });
        $('#storyImageInput').on('change', (e) => { this.handleFileSelect(e.target.files[0]); });
        $('#captionInput').on('input', (e) => { $('#captionOverlayDisplay').text($(e.target).val()).toggle(!!$(e.target).val()); });
        $('#textContentInput').on('input', (e) => { const text = $(e.target).val(); $('#textPreviewDisplay').text(text); this.updateCharCounter(text.length); });
        
        storyViewer.setupColorPresets('#bgColPresets', '#bgColorInput', '#textPreviewArea', 'background-color');
        storyViewer.setupColorPresets('#textColPresets', '#textColorInput', '#textPreviewArea', 'color');

        $('#btnCancelCreateStory').on('click', () => this.hide());
        $('#btnShareStory').on('click', () => this.share());
    },
    switchType(type) {
        this.currentType = type; $('.tab-btn').removeClass('active'); $(`.tab-btn[data-type="${type}"]`).addClass('active');
        $('.story-section').removeClass('active'); $(`#${type}StorySection`).addClass('active');
    },
    handleFileSelect(file) {
        if (!file) return;
        if (!['image/jpeg', 'image/png'].includes(file.type)) { alert('JPG/PNG only.'); return; }
        if (file.size > 5 * 1024 * 1024) { alert('Max 5MB.'); return; }
        this.selectedFile = file;
        const reader = new FileReader(); reader.onload = (e) => { $('#previewImg').attr('src', e.target.result).show(); $('.empty-preview').hide(); };
        reader.readAsDataURL(file);
    },
    updateCharCounter(len) { const counter = $('#charCounter'); counter.text(`${len} / 200`).css('color', len >= 180 ? '#ed4956' : '#8e8e8e'); },
    show() { $('#createStoryModal').fadeIn(200).css('display', 'flex'); $('body').css('overflow', 'hidden'); },
    hide() { $('#createStoryModal').fadeOut(200); $('body').css('overflow', ''); this.reset(); },
    reset() {
        this.selectedFile = null; $('#previewImg').hide(); $('.empty-preview').show();
        $('#captionInput, #textContentInput').val(''); $('#captionOverlayDisplay, #textPreviewDisplay').text('').hide();
        $('#charCounter').text('0 / 200'); this.switchType('image');
    },
    share() {
        const formData = new FormData(); formData.append('StoryType', this.currentType);
        if (this.currentType === 'image') { if (!this.selectedFile) return; formData.append('Image', this.selectedFile); formData.append('CaptionOverlay', $('#captionInput').val()); }
        else { const text = $('#textContentInput').val(); if (!text) return; formData.append('TextContent', text); formData.append('BgColor', $('#bgColorInput').val()); formData.append('TextColor', $('#textColorInput').val()); }
        const token = $('input[name="__RequestVerificationToken"]').val();
        $('#btnShareStory').prop('disabled', true).text('Sharing...');
        $.ajax({
            url: '/stories/create', type: 'POST', data: formData, processData: false, contentType: false,
            headers: { 'RequestVerificationToken': token },
            success: () => { this.hide(); storyViewer.fetchStories(); },
            error: (err) => { alert('Error: ' + (err.responseJSON?.error || 'Failed')); },
            complete: () => { $('#btnShareStory').prop('disabled', false).text('Share'); }
        });
    }
};

$(document).ready(() => { storyViewer.init(); });
