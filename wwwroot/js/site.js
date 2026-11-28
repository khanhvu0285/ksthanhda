// @ts-nocheck
(function () {
    const toggleBtn = document.getElementById('sidebarToggleBtn');
    if (toggleBtn) {
        toggleBtn.addEventListener('click', function () {
            if (window.innerWidth < 992) {
                document.body.classList.toggle('sidebar-mobile-open');
            } else {
                document.body.classList.toggle('sidebar-collapsed');
            }
        });
    }

    function dismissToast(toastEl) {
        if (!toastEl || toastEl.dataset.closing === '1') return;
        toastEl.dataset.closing = '1';
        toastEl.classList.add('is-hiding');
        window.setTimeout(function () {
            toastEl.remove();
        }, 230);
    }

    function bindToast(toastEl) {
        if (!toastEl) return;

        const closeBtn = toastEl.querySelector('.hotel-toast-close');
        if (closeBtn) {
            closeBtn.addEventListener('click', function () {
                dismissToast(toastEl);
            });
        }

        const progressBar = toastEl.querySelector('.hotel-toast-progress-bar');
        const reducedMotion = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;

        if (progressBar && !reducedMotion) {
            progressBar.addEventListener('animationend', function () {
                dismissToast(toastEl);
            });
        } else {
            const duration = Number(toastEl.dataset.autohide || 5000);
            window.setTimeout(function () {
                dismissToast(toastEl);
            }, duration);
        }
    }

    document.querySelectorAll('#hotelToastContainer .hotel-toast').forEach(bindToast);

    window.HotelToast = {
        show: function (message, type) {
            const container = document.getElementById('hotelToastContainer');
            if (!container || !message) return;

            const isError = type === 'error';
            const toast = document.createElement('div');
            toast.className = 'hotel-toast ' + (isError ? 'hotel-toast-error' : 'hotel-toast-success');
            toast.setAttribute('role', isError ? 'alert' : 'status');
            toast.dataset.autohide = '5000';

            const content = document.createElement('div');
            content.className = 'hotel-toast-content';

            const icon = document.createElement('div');
            icon.className = 'hotel-toast-icon';
            icon.setAttribute('aria-hidden', 'true');
            icon.textContent = isError ? '!' : '✓';

            const textWrap = document.createElement('div');
            textWrap.className = 'hotel-toast-text';

            const title = document.createElement('div');
            title.className = 'hotel-toast-title';
            title.textContent = isError ? 'Thông báo lỗi' : 'Thành công';

            const msg = document.createElement('div');
            msg.className = 'hotel-toast-message';
            msg.textContent = message;

            const closeBtn = document.createElement('button');
            closeBtn.type = 'button';
            closeBtn.className = 'btn-close hotel-toast-close';
            closeBtn.setAttribute('aria-label', 'Đóng');

            textWrap.appendChild(title);
            textWrap.appendChild(msg);
            content.appendChild(icon);
            content.appendChild(textWrap);
            content.appendChild(closeBtn);

            const track = document.createElement('div');
            track.className = 'hotel-toast-progress-track';
            const bar = document.createElement('div');
            bar.className = 'hotel-toast-progress-bar';
            track.appendChild(bar);

            toast.appendChild(content);
            toast.appendChild(track);
            container.appendChild(toast);

            bindToast(toast);
        }
    };
})();
