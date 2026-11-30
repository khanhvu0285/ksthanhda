// @ts-nocheck
(function () {
    const printBtn = document.getElementById('btnPrintHoaDon');
    if (printBtn) {
        printBtn.addEventListener('click', function () {
            window.print();
        });
    }

    const toggleEditBtn = document.getElementById('btnToggleEditInvoice');
    const formCard = document.getElementById('hoaDonFormCard');
    if (toggleEditBtn && formCard) {
        toggleEditBtn.addEventListener('click', function () {
            formCard.classList.toggle('d-none');
        });
    }

    async function submitAjax(form, errBox, btn) {
        if (!form) return;
        if (errBox) { errBox.textContent = ''; errBox.classList.add('d-none'); }
        if (btn) btn.disabled = true;
        try {
            const res = await fetch(form.action, {
                method: 'POST',
                body: new FormData(form),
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
            if (payload.data && typeof payload.data === 'string' && payload.data !== '00000000-0000-0000-0000-000000000000') {
                window.location.href = '/HoaDonTaiChinh/ChiTiet/' + encodeURIComponent(payload.data);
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

    const saveForm = document.getElementById('hoaDonSaveForm');
    if (saveForm) {
        saveForm.addEventListener('submit', function (e) {
            e.preventDefault();
            submitAjax(saveForm, document.getElementById('hdSaveError'), document.getElementById('hdSaveSubmitBtn'));
        });
    }

    const huyForm = document.getElementById('huyHoaDonForm');
    if (huyForm) {
        huyForm.addEventListener('submit', function (e) {
            e.preventDefault();
            submitAjax(huyForm, document.getElementById('hdHuyError'), document.getElementById('hdHuySubmitBtn'));
        });
    }
})();
