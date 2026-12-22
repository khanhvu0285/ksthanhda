// @ts-nocheck
(function () {
    function init() {
        const filterForm = document.getElementById('luuTruFilterForm');
        if (filterForm) {
            filterForm.querySelectorAll('select').forEach(function (el) {
                el.addEventListener('change', function () { filterForm.requestSubmit(); });
            });
        }

        const bs = window.bootstrap;
        if (!bs || !bs.Modal) return;

        const dpModalEl = document.getElementById('doiPhongModal');
        const dpForm = document.getElementById('doiPhongForm');
        const dpError = document.getElementById('doiPhongError');
        const dpBtn = document.getElementById('doiPhongSubmitBtn');
        const dpModal = dpModalEl ? bs.Modal.getOrCreateInstance(dpModalEl) : null;

        document.querySelectorAll('.js-open-doiphong').forEach(function (btn) {
            btn.addEventListener('click', function () {
                if (dpError) { dpError.textContent = ''; dpError.classList.add('d-none'); }
                document.getElementById('doiPhongLuuTruId').value = btn.dataset.id || '';
                document.getElementById('dpCurrentRoomLabel').textContent = btn.dataset.roomlabel || ('P.' + (btn.dataset.sophong || ''));
                document.getElementById('dpGuestLabel').textContent = btn.dataset.tenkhach || '';
                document.getElementById('doiPhongLyDo').value = '';
                if (dpModal) dpModal.show();
            });
        });

        if (window.HotelCheckOutModal) {
            window.HotelCheckOutModal.bind('.js-open-checkout');
        }

        async function submitAjax(form, errBox, btn, customFormData) {
            if (!form) return;
            if (errBox) { errBox.textContent = ''; errBox.classList.add('d-none'); }
            if (btn) btn.disabled = true;
            try {
                const fd = customFormData || new FormData(form);
                const payload = await window.HotelApi.post(form.getAttribute('action') || '/api/luutru/doi-phong', fd);
                if (!payload || !payload.success) {
                    if (payload && Array.isArray(payload.errors) && payload.errors.includes('OVER_CAPACITY')) {
                        const msg = (payload.message || 'Phòng đích vượt số khách tối đa tiêu chuẩn.') + ' Bạn có chắc chắn muốn tiếp tục đổi phòng không?';
                        const ok = window.HotelConfirm
                            ? await window.HotelConfirm.ask({
                                title: 'Cảnh báo vượt số khách tiêu chuẩn',
                                message: msg,
                                confirmText: 'Xác nhận đổi phòng',
                                cancelText: 'Hủy'
                            })
                            : window.confirm(msg);
                        if (ok) {
                            const retryFd = new FormData(form);
                            retryFd.set('XacNhanVuotSucChua', 'true');
                            return submitAjax(form, errBox, btn, retryFd);
                        }
                        return;
                    }
                    if (errBox) {
                        errBox.textContent = (payload && payload.message) ? payload.message : 'Thao tác thất bại.';
                        errBox.classList.remove('d-none');
                    }
                    return;
                }
                if (dpModal) dpModal.hide();
                if (window.HotelToast) window.HotelToast.show(payload.message || 'Đổi phòng thành công.', 'success');
                await window.HotelApi.syncContent();
            } finally {
                if (btn) btn.disabled = false;
            }
        }

        if (dpForm) dpForm.addEventListener('submit', function (e) { e.preventDefault(); submitAjax(dpForm, dpError, dpBtn); });
    }

    init();
    document.addEventListener('hotel:content-synced', init);
})();
