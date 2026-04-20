(function () {
    window.InstagramCloneApp = window.InstagramCloneApp || {};
    const app = window.InstagramCloneApp;

    app.getCsrfToken = function () {
        return document.querySelector('input[name="__RequestVerificationToken"]')?.value || "";
    };

    app.showConfirmModal = function ({ title, text, confirmText, onConfirm }) {
        const modalEl = document.getElementById('igConfirmModal');
        if (!modalEl) {
            if (onConfirm) onConfirm();
            return;
        }

        modalEl.querySelector('.js-modal-title').textContent = title || 'Confirm';
        modalEl.querySelector('.js-modal-text').textContent = text || 'Are you sure?';
        const confirmBtn = modalEl.querySelector('.js-modal-confirm-btn');
        confirmBtn.textContent = confirmText || 'Delete';

        const newBtn = confirmBtn.cloneNode(true);
        confirmBtn.parentNode.replaceChild(newBtn, confirmBtn);

        const modal = new bootstrap.Modal(modalEl);
        newBtn.addEventListener('click', () => {
            modal.hide();
            if (onConfirm) onConfirm();
        });

        modal.show();
    };

    app.showToast = function (message) {
        const toastEl = document.getElementById('liveToast');
        const toastMsg = document.getElementById('toastMessage');
        if (toastEl && toastMsg && message) {
            toastMsg.textContent = message;
            const toast = bootstrap.Toast.getOrCreateInstance(toastEl);
            toast.show();
        }
    };
})();
