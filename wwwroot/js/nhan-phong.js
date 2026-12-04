// @ts-nocheck
(function () {
    const form = document.getElementById('nhanPhongForm');
    if (!form) return;

    const errBox = document.getElementById('nhanPhongError');
    const submitBtn = document.getElementById('npSubmitBtn');
    const hinhThucEl = document.getElementById('npHinhThucThue');
    const donGiaEl = document.getElementById('npDonGia');
    const gioTraEl = document.getElementById('npGioTraDuKien');
    const scheduleWarnBox = document.getElementById('npScheduleWarningBox');
    const khSelectEl = document.getElementById('npKhachHangId');
    const quickBoxEl = document.getElementById('npQuickGuestBox');
    const bookingKhIdEl = document.getElementById('npBookingKhachId');
    const restoreBookingBtn = document.getElementById('npRestoreBookingGuestBtn');

    const prices = {
        '1': form.dataset.giagio || '0',
        '2': form.dataset.giaquadem || '0',
        '3': form.dataset.giangay || '0'
    };

    const bizStartHour = Math.min(23, Math.max(0, Number(form.dataset.bizstart || 6)));
    const isBooked = form.dataset.isbooked === '1';
    let gioTraManuallyEdited = false;

    function toLocalInputValue(dateObj) {
        const pad = function (n) { return String(n).padStart(2, '0'); };
        return dateObj.getFullYear() + '-' + pad(dateObj.getMonth() + 1) + '-' + pad(dateObj.getDate())
            + 'T' + pad(dateObj.getHours()) + ':' + pad(dateObj.getMinutes());
    }

    function computeSuggestedWalkInCheckout(ht) {
        const now = new Date();
        if (ht === '1') {
            return new Date(now.getTime() + 2 * 60 * 60 * 1000);
        }
        if (ht === '2') {
            const checkout = new Date(now.getFullYear(), now.getMonth(), now.getDate(), 12, 0, 0, 0);
            if (now.getHours() >= bizStartHour) {
                checkout.setDate(checkout.getDate() + 1);
            }
            return checkout;
        }
        return new Date(now.getTime() + 24 * 60 * 60 * 1000);
    }

    let currentScheduleConflictMsg = (scheduleWarnBox && scheduleWarnBox.classList.contains('alert-danger'))
        ? (scheduleWarnBox.textContent || '').trim()
        : '';

    async function refreshScheduleWarning() {
        if (!scheduleWarnBox) return;
        const warnUrl = form.dataset.schedulewarnurl;
        const phongId = form.dataset.phongid;
        if (!warnUrl || !phongId) return;

        const params = new URLSearchParams();
        params.set('phongId', phongId);
        if (form.dataset.datphongid) params.set('datPhongId', form.dataset.datphongid);
        if (hinhThucEl && hinhThucEl.value) params.set('hinhThucThue', hinhThucEl.value);
        if (gioTraEl && gioTraEl.value) params.set('gioTraDuKien', gioTraEl.value);

        try {
            const res = await fetch(warnUrl + '?' + params.toString(), {
                headers: { 'X-Requested-With': 'XMLHttpRequest' }
            });
            const payload = await res.json().catch(function () { return null; });
            const w = payload && payload.success ? payload.data : null;
            if (!w || (!w.hasConflict && !w.hasTightScheduleNotice)) {
                currentScheduleConflictMsg = '';
                scheduleWarnBox.textContent = '';
                scheduleWarnBox.classList.add('d-none');
                scheduleWarnBox.classList.remove('alert-danger', 'alert-warning');
                return;
            }
            currentScheduleConflictMsg = w.hasConflict ? (w.message || '') : '';
            scheduleWarnBox.textContent = w.message || '';
            scheduleWarnBox.classList.remove('d-none', 'alert-danger', 'alert-warning');
            scheduleWarnBox.classList.add(w.hasConflict ? 'alert-danger' : 'alert-warning');
        } catch {
            // Ignore transient warning lookup errors
        }
    }

    if (hinhThucEl && donGiaEl) {
        hinhThucEl.addEventListener('change', function () {
            const ht = hinhThucEl.value || '3';
            donGiaEl.value = prices[ht] || '0';
            if (!isBooked && !gioTraManuallyEdited && gioTraEl) {
                gioTraEl.value = toLocalInputValue(computeSuggestedWalkInCheckout(ht));
            }
            refreshScheduleWarning();
        });
    }

    if (gioTraEl) {
        gioTraEl.addEventListener('change', function () {
            gioTraManuallyEdited = true;
            refreshScheduleWarning();
        });
        gioTraEl.addEventListener('input', function () {
            gioTraManuallyEdited = true;
            refreshScheduleWarning();
        });
    }

    if (window.HotelCompanyInvoice) {
        window.HotelCompanyInvoice.bind({ checkboxId: 'npCoXuatHoaDon', prefix: 'np' });
    }

    function syncPrimaryGuestUi() {
        if (khSelectEl && quickBoxEl) {
            quickBoxEl.classList.toggle('d-none', !!khSelectEl.value);
        }
        if (restoreBookingBtn && khSelectEl && bookingKhIdEl) {
            const isSameAsBooking = (khSelectEl.value || '').toLowerCase() === (bookingKhIdEl.value || '').toLowerCase();
            restoreBookingBtn.classList.toggle('d-none', isSameAsBooking);
        }
    }

    if (khSelectEl) {
        khSelectEl.addEventListener('change', syncPrimaryGuestUi);
        syncPrimaryGuestUi();
    }

    if (restoreBookingBtn && khSelectEl && bookingKhIdEl) {
        restoreBookingBtn.addEventListener('click', function () {
            khSelectEl.value = bookingKhIdEl.value || '';
            khSelectEl.dispatchEvent(new Event('change', { bubbles: true }));
        });
    }

    if (window.HotelCccdQr) {
        window.HotelCccdQr.bindGuestForm({
            scanBtnEl: document.getElementById('npPrimaryQrScanBtn'),
            hoTenEl: document.getElementById('npTenKhachMoi'),
            soGiayToEl: document.getElementById('npCccdMoi'),
            gioiTinhEl: document.getElementById('npGioiTinhMoi'),
            namSinhEl: document.getElementById('npNamSinhMoi'),
            ngaySinhEl: document.getElementById('npNgaySinhMoi'),
            fileTruocEl: document.getElementById('npFileCccdTruoc'),
            onBeforeFill: function () {
                if (khSelectEl && khSelectEl.value) {
                    khSelectEl.value = '';
                    khSelectEl.dispatchEvent(new Event('change', { bubbles: true }));
                }
            }
        });
    }

    const maxGuests = Number(form.dataset.maxguests || 2);

    const roster = window.HotelCheckInRoster
        ? window.HotelCheckInRoster.create({
            prefix: 'np',
            maxGuests: maxGuests,
            soNguoiInputId: 'npSoNguoiO',
            primarySelectId: khSelectEl ? 'npKhachHangId' : null,
            primaryNameInputId: 'npTenKhachMoi',
            primaryGioiTinhInputId: 'npGioiTinhMoi',
            primaryNamSinhInputId: 'npNamSinhMoi',
            primaryNgaySinhInputId: 'npNgaySinhMoi',
            primarySdtInputId: 'npSdtMoi',
            primaryCccdInputId: 'npCccdMoi',
            primaryFileTruocInputId: 'npFileCccdTruoc',
            primaryFileSauInputId: 'npFileCccdSau',
            editPrimaryBtnId: 'npEditPrimaryBtn',
            getBookingPrimaryId: function () { return khSelectEl ? (khSelectEl.value || '') : (bookingKhIdEl ? bookingKhIdEl.value : ''); }
        })
        : null;

    if (roster) {
        roster.reset(1);
    }

    function showError(msg) {
        if (!errBox) return;
        errBox.textContent = msg || 'Có lỗi xảy ra.';
        errBox.classList.remove('d-none');
        window.scrollTo({ top: 0, behavior: 'smooth' });
    }

    form.addEventListener('submit', async function (e) {
        e.preventDefault();
        if (errBox) {
            errBox.textContent = '';
            errBox.classList.add('d-none');
        }

        const fd = new FormData(form);
        if (roster) {
            let rosterRes = roster.appendToFormData(fd);
            if (!rosterRes.ok && rosterRes.needsConfirm) {
                const confirmed = await roster.confirmOverCapacity(rosterRes.total);
                if (!confirmed) return;
                rosterRes = roster.appendToFormData(fd);
            }
            if (!rosterRes.ok) {
                showError(rosterRes.message);
                return;
            }
        }

        if (currentScheduleConflictMsg) {
            const msg = currentScheduleConflictMsg + ' Bạn vẫn muốn tiếp tục nhận phòng không?';
            const ok = window.HotelConfirm
                ? await window.HotelConfirm.ask({
                    title: 'Cảnh báo lịch giữ phòng',
                    message: msg,
                    confirmText: 'Vẫn nhận phòng',
                    cancelText: 'Quay lại chỉnh'
                })
                : window.confirm(msg);
            if (!ok) return;
            fd.set('XacNhanBoQuaCanhBao', 'true');
        }

        if (submitBtn) submitBtn.disabled = true;
        try {
            const res = await fetch(form.action, {
                method: 'POST',
                body: fd,
                headers: { 'X-Requested-With': 'XMLHttpRequest' }
            });
            const payload = await res.json().catch(function () { return null; });
            if (!res.ok || !payload || !payload.success) {
                showError((payload && payload.message) ? payload.message : 'Không thể nhận phòng.');
                return;
            }

            window.location.href = form.dataset.returnurl || '/Phong';
        } catch {
            showError('Lỗi kết nối đến máy chủ.');
        } finally {
            if (submitBtn) submitBtn.disabled = false;
        }
    });
})();
