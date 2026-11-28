// @ts-nocheck
(function () {
    const bs = window.bootstrap;
    if (!bs || !bs.Modal) return;

    const modalEl = document.getElementById('dongCaModal');
    const form = document.getElementById('dongCaForm');
    const errorBox = document.getElementById('dongCaError');
    const submitBtn = document.getElementById('dongCaSubmitBtn');
    const modal = modalEl ? bs.Modal.getOrCreateInstance(modalEl) : null;

    function formatMoney(value) {
        const amount = Number(value || 0);
        return Number.isFinite(amount)
            ? amount.toLocaleString('en-US') + ' đ'
            : '0 đ';
    }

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
                const res = await fetch(form.action, {
                    method: 'POST',
                    body: new FormData(form),
                    headers: { 'X-Requested-With': 'XMLHttpRequest' }
                });
                const payload = await res.json().catch(function () { return null; });
                if (!res.ok || !payload || !payload.success) {
                    if (errorBox) {
                        errorBox.textContent = (payload && payload.message) ? payload.message : 'Không thể đóng ca thu ngân.';
                        errorBox.classList.remove('d-none');
                    }
                    return;
                }
                window.location.reload();
            } catch {
                if (errorBox) {
                    errorBox.textContent = 'Lỗi kết nối đến máy chủ.';
                    errorBox.classList.remove('d-none');
                }
            } finally {
                if (submitBtn) submitBtn.disabled = false;
            }
        });
    }
})();
