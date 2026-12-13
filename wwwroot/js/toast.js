// Toast notification system
// ARIA-compliant live region announcements

(function () {
    let container = null;
    let toastId = 0;

    function initContainer() {
        if (container) return container;
        container = document.createElement('div');
        container.id = 'toast-container';
        container.className = 'toast-container position-fixed bottom-0 end-0 p-3';
        container.setAttribute('role', 'region');
        container.setAttribute('aria-label', 'Notifications');
        container.setAttribute('aria-live', 'polite');
        container.setAttribute('aria-atomic', 'true');
        document.body.appendChild(container);
        return container;
    }

    function createToast(message, type = 'info', options = {}) {
        const id = 'toast-' + (++toastId);
        const autoDismiss = options.autoDismiss !== false;
        const delay = options.delay || 5000;

        const icons = {
            success: '✓',
            error: '✕',
            warning: '⚠',
            info: 'ℹ'
        };

        const classes = {
            success: 'bg-success text-white',
            error: 'bg-danger text-white',
            warning: 'bg-warning text-dark',
            info: 'bg-info text-dark'
        };

        const toast = document.createElement('div');
        toast.id = id;
        toast.className = `toast ${classes[type] || classes.info} align-items-center`;
        toast.setAttribute('role', 'alert');
        toast.setAttribute('aria-live', 'assertive');
        toast.setAttribute('aria-atomic', 'true');
        toast.innerHTML = `
            <div class="d-flex">
                <div class="toast-body">
                    <span class="me-2" aria-hidden="true">${icons[type] || icons.info}</span>
                    ${message}
                </div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
        `;

        initContainer().appendChild(toast);

        const bsToast = new bootstrap.Toast(toast, { autohide: autoDismiss, delay });
        bsToast.show();

        toast.addEventListener('hidden.bs.toast', function () {
            toast.remove();
        });

        return { id, hide: () => bsToast.hide() };
    }

    window.toast = {
        success: (msg, opts) => createToast(msg, 'success', opts),
        error: (msg, opts) => createToast(msg, 'error', opts),
        warning: (msg, opts) => createToast(msg, 'warning', opts),
        info: (msg, opts) => createToast(msg, 'info', opts)
    };
})();