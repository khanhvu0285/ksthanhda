// @ts-nocheck
(function () {

    const filterForm = document.getElementById('datPhongFilterForm');
    if (filterForm) {
        filterForm.querySelectorAll('select').forEach(function (el) {
            el.addEventListener('change', function () { filterForm.requestSubmit(); });
        });
    }

    const bs = window.bootstrap;
    if (!bs || !bs.Modal) return;

    const createModalEl = document.getElementById('createDatPhongModal');
    const createForm = document.getElementById('createDatPhongForm');
    const createError = document.getElementById('createDatPhongError');
    const createSubmitBtn = document.getElementById('createDatPhongSubmitBtn');

    const huyModalEl = document.getElementById('huyDatPhongModal');
    const huyForm = document.getElementById('huyDatPhongForm');
    const huyError = document.getElementById('huyDatPhongError');
    const huySubmitBtn = document.getElementById('huyDatPhongSubmitBtn');

    const createModal = createModalEl ? bs.Modal.getOrCreateInstance(createModalEl) : null;
    const huyModal = huyModalEl ? bs.Modal.getOrCreateInstance(huyModalEl) : null;

    const khSelect = document.getElementById('dpKhachHangId');
    const quickBox = document.getElementById('dpQuickGuestBox');
    if (khSelect && quickBox) {
        khSelect.addEventListener('change', function () {
            quickBox.classList.toggle('d-none', !!khSelect.value);
        });
    }

    const dpPhongIds = document.getElementById('dpPhongIds');
    const dpHinhThuc = document.getElementById('dpHinhThucThue');
    const dpSoNguoi = document.getElementById('dpSoNguoiDuKien');
    const dpSummary = document.getElementById('dpRoomSummary');

    function getSelectionCapacityAndTotal() {
        if (!dpPhongIds) return { count: 0, maxGuests: 0, totalUnitPrice: 0 };
        const ht = dpHinhThuc ? dpHinhThuc.value : '3';
        let maxGuests = 0;
        let totalUnitPrice = 0;
        const selected = Array.from(dpPhongIds.selectedOptions || []);
        selected.forEach(function (opt) {
            maxGuests += Number(opt.dataset.maxguests || 2);
            const price = ht === '1'
                ? Number(opt.dataset.giagio || 0)
                : (ht === '2' ? Number(opt.dataset.giaquadem || 0) : Number(opt.dataset.giangay || 0));
            totalUnitPrice += price;
        });
        return { count: selected.length, maxGuests: maxGuests, totalUnitPrice: totalUnitPrice };
    }

    function updateBookingSummary() {
        const info = getSelectionCapacityAndTotal();
        if (dpSoNguoi) {
            dpSoNguoi.max = '50';
        }
        if (!dpSummary) return;
        if (info.count === 0) {
            dpSummary.className = 'form-text small text-muted';
            dpSummary.textContent = 'Chọn phòng để xem sức chứa tối đa và đơn giá dự kiến.';
            return;
        }
        const htLabel = dpHinhThuc && dpHinhThuc.options[dpHinhThuc.selectedIndex]
            ? dpHinhThuc.options[dpHinhThuc.selectedIndex].text.toLowerCase()
            : 'theo ngày';
        const guestCount = dpSoNguoi ? Number(dpSoNguoi.value || 1) : 1;
        const over = guestCount > info.maxGuests;
        dpSummary.className = over ? 'form-text small text-danger fw-semibold' : 'form-text small text-primary fw-semibold';
        dpSummary.textContent = 'Đã chọn ' + info.count + ' phòng • Tiêu chuẩn tối đa ' + info.maxGuests
            + ' khách • Đơn giá (' + htLabel + '): ' + info.totalUnitPrice.toLocaleString('vi-VN') + ' đ'
            + (over ? (' (Vượt sức chứa tiêu chuẩn!)') : '');
    }

    if (dpPhongIds) dpPhongIds.addEventListener('change', updateBookingSummary);
    if (dpHinhThuc) dpHinhThuc.addEventListener('change', updateBookingSummary);
    if (dpSoNguoi) dpSoNguoi.addEventListener('input', updateBookingSummary);

    function toLocalInputValue(dateObj) {
        const pad = function (n) { return String(n).padStart(2, '0'); };
        return dateObj.getFullYear() + '-' + pad(dateObj.getMonth() + 1) + '-' + pad(dateObj.getDate())
            + 'T' + pad(dateObj.getHours()) + ':' + pad(dateObj.getMinutes());
    }

    document.querySelectorAll('.js-open-create-datphong').forEach(function (btn) {
        btn.addEventListener('click', function () {
            if (createError) { createError.textContent = ''; createError.classList.add('d-none'); }
            const now = new Date();
            const tomorrow = new Date(now.getTime() + 24 * 60 * 60 * 1000);
            const nhanEl = document.getElementById('dpNgayNhan');
            const traEl = document.getElementById('dpNgayTra');
            if (nhanEl && !nhanEl.value) nhanEl.value = toLocalInputValue(now);
            if (traEl && !traEl.value) traEl.value = toLocalInputValue(tomorrow);
            updateBookingSummary();
            if (createModal) createModal.show();
        });
    });

    document.querySelectorAll('.js-open-huy-datphong').forEach(function (btn) {
        btn.addEventListener('click', function () {
            if (huyError) { huyError.textContent = ''; huyError.classList.add('d-none'); }
            document.getElementById('huyDpId').value = btn.dataset.id || '';
            document.getElementById('huyDpMaLabel').textContent = btn.dataset.ma || '';
            document.getElementById('huyDpLyDo').value = '';
            if (huyModal) huyModal.show();
        });
    });

    async function submitAjax(form, errBox, btn, customFormData) {
        if (!form) return;
        if (errBox) { errBox.textContent = ''; errBox.classList.add('d-none'); }
        if (btn) btn.disabled = true;
        try {
            const res = await fetch(form.action, {
                method: 'POST',
                body: customFormData || new FormData(form),
                headers: { 'X-Requested-With': 'XMLHttpRequest' }
            });
            const payload = await res.json().catch(function () { return null; });
            if (!res.ok || !payload || !payload.success) {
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

    if (createForm) createForm.addEventListener('submit', async function (e) {
        e.preventDefault();
        const info = getSelectionCapacityAndTotal();
        const guestCount = dpSoNguoi ? Number(dpSoNguoi.value || 1) : 1;
        const fd = new FormData(createForm);
        if (info.count > 0 && guestCount > info.maxGuests) {
            const msg = 'Số khách dự kiến (' + guestCount + ' người) vượt quá sức chứa tiêu chuẩn của các phòng đã chọn ('
                + info.maxGuests + ' người). Bạn có chắc chắn muốn đặt với ' + guestCount + ' khách không?';
            const ok = window.HotelConfirm
                ? await window.HotelConfirm.ask({
                    title: 'Cảnh báo vượt số khách tiêu chuẩn',
                    message: msg,
                    confirmText: 'Xác nhận đặt phòng',
                    cancelText: 'Hủy'
                })
                : window.confirm(msg);
            if (!ok) return;
            fd.set('XacNhanVuotSucChua', 'true');
        }
        submitAjax(createForm, createError, createSubmitBtn, fd);
    });
    if (huyForm) huyForm.addEventListener('submit', function (e) { e.preventDefault(); submitAjax(huyForm, huyError, huySubmitBtn); });
})();
