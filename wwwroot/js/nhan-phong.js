// @ts-nocheck
(function () {
    const form = document.getElementById('nhanPhongForm');
    if (!form) return;

    const errBox = document.getElementById('nhanPhongError');
    const submitBtn = document.getElementById('npSubmitBtn');
    const hinhThucEl = document.getElementById('npHinhThucThue');
    const donGiaEl = document.getElementById('npDonGia');
    const khSelectEl = document.getElementById('npKhachHangId');
    const quickBoxEl = document.getElementById('npQuickGuestBox');
    const bookingKhIdEl = document.getElementById('npBookingKhachId');

    const prices = {
        '1': form.dataset.giagio || '0',
        '2': form.dataset.giaquadem || '0',
        '3': form.dataset.giangay || '0'
    };

    if (hinhThucEl && donGiaEl) {
        hinhThucEl.addEventListener('change', function () {
            donGiaEl.value = prices[hinhThucEl.value || '3'] || '0';
        });
    }

    if (khSelectEl && quickBoxEl) {
        khSelectEl.addEventListener('change', function () {
            quickBoxEl.classList.toggle('d-none', !!khSelectEl.value);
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
            primarySdtInputId: 'npSdtMoi',
            primaryCccdInputId: 'npCccdMoi',
            getBookingPrimaryId: function () { return bookingKhIdEl ? bookingKhIdEl.value : ''; }
        })
        : null;

    if (roster) {
        roster.reset(1);
        if (bookingKhIdEl) {
            const labelEl = document.querySelector('#nhanPhongForm .app-card .fw-bold.text-dark');
            roster.setPrimaryBookingLabel(labelEl ? labelEl.textContent.trim() : '');
        }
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
            const rosterRes = roster.appendToFormData(fd);
            if (!rosterRes.ok) {
                showError(rosterRes.message);
                return;
            }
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
