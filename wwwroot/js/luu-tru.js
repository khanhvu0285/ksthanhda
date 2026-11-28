// @ts-nocheck
(function () {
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

    const coModalEl = document.getElementById('checkOutModal');
    const coForm = document.getElementById('checkOutForm');
    const coError = document.getElementById('checkOutError');
    const coBtn = document.getElementById('checkOutSubmitBtn');

    const dpModal = dpModalEl ? bs.Modal.getOrCreateInstance(dpModalEl) : null;
    const coModal = coModalEl ? bs.Modal.getOrCreateInstance(coModalEl) : null;

    let baseDebt = 0;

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

    const phuThuEl = document.getElementById('coPhuThuQuaGio');
    const thuThemEl = document.getElementById('coThuThem');
    if (phuThuEl && thuThemEl) {
        phuThuEl.addEventListener('input', function () {
            const extra = Number(phuThuEl.value || 0);
            thuThemEl.value = String(Math.max(0, baseDebt + extra));
        });
    }

    document.querySelectorAll('.js-open-checkout').forEach(function (btn) {
        btn.addEventListener('click', function () {
            if (coError) { coError.textContent = ''; coError.classList.add('d-none'); }
            baseDebt = Number(btn.dataset.conno || 0);
            document.getElementById('coLuuTruId').value = btn.dataset.id || '';
            document.getElementById('coRoomLabel').textContent = btn.dataset.roomlabel || ('P.' + (btn.dataset.sophong || ''));
            document.getElementById('coGuestLabel').textContent = btn.dataset.tenkhach || '';
            document.getElementById('coConNoLabel').textContent = baseDebt.toLocaleString('vi-VN') + ' đ';
            document.getElementById('coPhuThuQuaGio').value = '0';
            document.getElementById('coThuThem').value = String(Math.max(0, baseDebt));
            document.getElementById('coGhiChu').value = '';
            const cb = document.getElementById('coXuatHoaDon');
            if (cb) cb.checked = btn.dataset.xuathd === 'true';
            if (coModal) coModal.show();
        });
    });

    async function submitAjax(form, errBox, btn, customFormData) {
        if (!form) return;
        if (errBox) { errBox.textContent = ''; errBox.classList.add('d-none'); }
        if (btn) btn.disabled = true;
        try {
            const fd = customFormData || new FormData(form);
            const res = await fetch(form.action, {
                method: 'POST',
                body: fd,
                headers: { 'X-Requested-With': 'XMLHttpRequest' }
            });
            const payload = await res.json().catch(function () { return null; });
            if (!res.ok || !payload || !payload.success) {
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
            window.location.reload();
        } catch {
            if (errBox) {
                errBox.textContent = 'Lỗi kết nối đến máy chủ.';
                errBox.classList.remove('d-none');
            }
        } finally {
            if (btn) btn.disabled = false;
        }
    }

    if (dpForm) dpForm.addEventListener('submit', function (e) { e.preventDefault(); submitAjax(dpForm, dpError, dpBtn); });
    if (coForm) coForm.addEventListener('submit', function (e) { e.preventDefault(); submitAjax(coForm, coError, coBtn); });
})();
