// @ts-nocheck
(function () {
    function formatMoney(value) {
        const amount = Number(value || 0);
        return Number.isFinite(amount)
            ? amount.toLocaleString('vi-VN') + ' đ'
            : '0 đ';
    }

    function init() {
        const moCaForm = document.querySelector('form[action*="MoCa"], #moCaForm');
        if (moCaForm) {
            moCaForm.addEventListener('submit', async function (e) {
                e.preventDefault();
                const submitBtn = moCaForm.querySelector('button[type="submit"]');
                if (submitBtn) submitBtn.disabled = true;
                try {
                    const res = await window.HotelApi.post('/api/cathungan/mo-ca', window.HotelApi.buildFormData(moCaForm, 'MoCaForm'));
                    if (!res.success) {
                        if (window.HotelToast) window.HotelToast.show(res.message || 'Không thể mở ca thu ngân.', 'error');
                        return;
                    }
                    if (window.HotelToast) window.HotelToast.show(res.message || 'Mở ca thu ngân thành công.', 'success');
                    await window.HotelApi.syncContent();
                } finally {
                    if (submitBtn) submitBtn.disabled = false;
                }
            });
        }

        const bs = window.bootstrap;
        if (!bs || !bs.Modal) return;

        const modalEl = document.getElementById('dongCaModal');
        const form = document.getElementById('dongCaForm');
        const errorBox = document.getElementById('dongCaError');
        const submitBtn = document.getElementById('dongCaSubmitBtn');
        const modal = modalEl ? bs.Modal.getOrCreateInstance(modalEl) : null;

        document.querySelectorAll('.js-open-dongca-modal').forEach(function (btn) {
            btn.addEventListener('click', function () {
                if (errorBox) { errorBox.textContent = ''; errorBox.classList.add('d-none'); }
                const idEl = document.getElementById('dongCaId');
                const userEl = document.getElementById('dongCaUserLabel');
                const amtEl = document.getElementById('dongCaTienThucTe');
                const noteEl = document.getElementById('dongCaGhiChu');
                const cashExpectedEl = document.getElementById('dongCaTienMatDuKien');
                const transferEl = document.getElementById('dongCaChuyenKhoan');
                if (idEl) idEl.value = btn.dataset.id || '';
                if (userEl) userEl.textContent = btn.dataset.nguoidung || '';
                if (amtEl) amtEl.value = btn.dataset.dukien || '0';
                if (noteEl) noteEl.value = '';
                if (cashExpectedEl) cashExpectedEl.textContent = formatMoney(btn.dataset.dukien);
                if (transferEl) transferEl.textContent = formatMoney(btn.dataset.chuyenkhoan);
                if (modal) modal.show();
            });
        });

        if (form) {
            form.addEventListener('submit', async function (e) {
                e.preventDefault();
                if (errorBox) { errorBox.textContent = ''; errorBox.classList.add('d-none'); }
                if (submitBtn) submitBtn.disabled = true;
                try {
                    const res = await window.HotelApi.post('/api/cathungan/dong-ca', window.HotelApi.buildFormData(form));
                    if (!res.success) {
                        if (errorBox) {
                            errorBox.textContent = res.message || 'Không thể đóng ca thu ngân.';
                            errorBox.classList.remove('d-none');
                        }
                        return;
                    }
                    if (modal) modal.hide();
                    if (window.HotelToast) window.HotelToast.show(res.message || 'Đóng ca thu ngân thành công.', 'success');
                    await window.HotelApi.syncContent();
                } finally {
                    if (submitBtn) submitBtn.disabled = false;
                }
            });
        }
    }

    init();
    document.addEventListener('hotel:content-synced', init);
})();
