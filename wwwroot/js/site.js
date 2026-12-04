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

    window.HotelConfirm = (function () {
        let modalEl = null;
        let activeResolver = null;
        let confirmed = false;

        function ensureModal() {
            if (modalEl) return modalEl;

            modalEl = document.createElement('div');
            modalEl.className = 'modal fade';
            modalEl.id = 'hotelGlobalConfirmModal';
            modalEl.tabIndex = -1;
            modalEl.setAttribute('aria-hidden', 'true');
            modalEl.style.zIndex = '1065';
            modalEl.innerHTML =
                '<div class="modal-dialog modal-dialog-centered">' +
                '  <div class="modal-content border-0 shadow-lg">' +
                '    <div class="modal-header border-bottom-0 pb-1">' +
                '      <h5 class="modal-title fw-bold d-flex align-items-center gap-2 text-warning-emphasis">' +
                '        <span class="badge rounded-pill bg-warning-subtle text-warning-emphasis px-2 py-1">!</span>' +
                '        <span id="hotelConfirmTitle">Xác nhận</span>' +
                '      </h5>' +
                '      <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Đóng"></button>' +
                '    </div>' +
                '    <div class="modal-body pt-2 pb-3">' +
                '      <p id="hotelConfirmMessage" class="mb-0 small text-secondary" style="line-height: 1.55;"></p>' +
                '    </div>' +
                '    <div class="modal-footer border-top-0 pt-0">' +
                '      <button type="button" class="btn btn-sm btn-light border fw-semibold" id="hotelConfirmCancelBtn" data-bs-dismiss="modal">Hủy</button>' +
                '      <button type="button" class="btn btn-sm btn-warning fw-semibold text-dark" id="hotelConfirmOkBtn">Xác nhận tiếp tục</button>' +
                '    </div>' +
                '  </div>' +
                '</div>';

            document.body.appendChild(modalEl);

            const okBtn = modalEl.querySelector('#hotelConfirmOkBtn');
            okBtn.addEventListener('click', function () {
                confirmed = true;
                const bs = window.bootstrap;
                if (bs && bs.Modal) {
                    bs.Modal.getOrCreateInstance(modalEl).hide();
                }
            });

            modalEl.addEventListener('shown.bs.modal', function () {
                const backdrops = document.querySelectorAll('.modal-backdrop');
                if (backdrops.length > 1) {
                    backdrops[backdrops.length - 1].style.zIndex = '1060';
                }
            });

            modalEl.addEventListener('hidden.bs.modal', function () {
                const resolve = activeResolver;
                activeResolver = null;
                const result = confirmed;
                confirmed = false;
                if (resolve) resolve(result);
            });

            return modalEl;
        }

        return {
            ask: function (opts) {
                const title = (opts && opts.title) || 'Xác nhận thao tác';
                const message = (opts && opts.message) || '';
                const confirmText = (opts && opts.confirmText) || 'Xác nhận tiếp tục';
                const cancelText = (opts && opts.cancelText) || 'Hủy';

                const bs = window.bootstrap;
                if (!bs || !bs.Modal) {
                    return Promise.resolve(window.confirm(message || title));
                }

                const el = ensureModal();
                el.querySelector('#hotelConfirmTitle').textContent = title;
                el.querySelector('#hotelConfirmMessage').textContent = message;
                el.querySelector('#hotelConfirmOkBtn').textContent = confirmText;
                el.querySelector('#hotelConfirmCancelBtn').textContent = cancelText;

                confirmed = false;
                return new Promise(function (resolve) {
                    activeResolver = resolve;
                    bs.Modal.getOrCreateInstance(el).show();
                });
            }
        };
    })();

    window.HotelCompanyInvoice = {
        bind: function (opts) {
            const cb = document.getElementById(opts.checkboxId);
            const box = document.getElementById(opts.prefix + 'InvoiceCompanyBox');
            if (!cb || !box) return null;

            const loaiEl = opts.loaiGiaoDichSelectId ? document.getElementById(opts.loaiGiaoDichSelectId) : null;
            const wrapEl = opts.wrapperId ? document.getElementById(opts.wrapperId) : null;
            const requireWhenVisible = box.dataset.requiredWhenVisible === 'true';
            const fields = box.querySelectorAll('.js-inv-field');

            function sync() {
                const isRefund = loaiEl && Number(loaiEl.value || 1) === 3;
                if (wrapEl) wrapEl.classList.toggle('d-none', !!isRefund);
                const show = !isRefund && cb.checked;
                box.classList.toggle('d-none', !show);
                fields.forEach(function (f) {
                    if (requireWhenVisible && show) {
                        f.setAttribute('required', 'required');
                    } else {
                        f.removeAttribute('required');
                    }
                });
            }

            cb.addEventListener('change', sync);
            if (loaiEl) loaiEl.addEventListener('change', sync);
            sync();

            return {
                sync: sync,
                setValues: function (data) {
                    if (!data) return;
                    const tenEl = document.getElementById(opts.prefix + 'TenDonVi');
                    const mstEl = document.getElementById(opts.prefix + 'MaSoThue');
                    const dcEl = document.getElementById(opts.prefix + 'DiaChi');
                    const emailEl = document.getElementById(opts.prefix + 'EmailNhan');
                    if (tenEl) tenEl.value = data.tenDonVi || '';
                    if (mstEl) mstEl.value = data.maSoThue || '';
                    if (dcEl) dcEl.value = data.diaChi || '';
                    if (emailEl) emailEl.value = data.emailNhan || '';
                    sync();
                }
            };
        }
    };

    function bindTooltipEl(el) {
        if (!el || el.dataset.bsTipInit === '1' || !window.bootstrap || !window.bootstrap.Tooltip) return null;
        el.dataset.bsTipInit = '1';
        const tip = window.bootstrap.Tooltip.getOrCreateInstance(el, {
            container: 'body',
            trigger: 'hover',
            delay: { show: 60, hide: 0 }
        });
        el.addEventListener('click', function () {
            tip.hide();
        });
        return tip;
    }

    if (window.bootstrap && window.bootstrap.Tooltip) {
        document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(bindTooltipEl);
        document.addEventListener('mouseover', function (e) {
            const target = e.target && e.target.closest ? e.target.closest('[data-bs-toggle="tooltip"]') : null;
            if (!target || target.dataset.bsTipInit === '1') return;
            const tip = bindTooltipEl(target);
            if (tip) tip.show();
        });
    }
})();
