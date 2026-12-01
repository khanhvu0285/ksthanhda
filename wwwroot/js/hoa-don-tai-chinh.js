// @ts-nocheck
(function () {
    const printBtn = document.getElementById('btnPrintHoaDon');
    if (printBtn) {
        const tokenForm = document.getElementById('hdPrintTokenForm');
        const tokenEl = tokenForm ? tokenForm.querySelector('input[name="__RequestVerificationToken"]') : null;

        printBtn.addEventListener('click', async function () {
            const invoiceId = printBtn.dataset.invoiceId;
            if (!invoiceId) {
                window.print();
                return;
            }

            const originalLabel = printBtn.textContent;
            printBtn.disabled = true;
            printBtn.textContent = 'Đang in...';

            try {
                const fd = new FormData();
                if (tokenEl) fd.append('__RequestVerificationToken', tokenEl.value);
                fd.append('id', invoiceId);

                const res = await fetch('/MayIn/InBienLai', {
                    method: 'POST',
                    body: fd,
                    headers: { 'X-Requested-With': 'XMLHttpRequest' }
                });
                const payload = await res.json().catch(function () { return null; });

                if (!res.ok || !payload || !payload.success) {
                    const message = (payload && payload.message) ? payload.message : 'Không gửi được lệnh in tới máy in.';
                    if (window.HotelToast) window.HotelToast.show(message, 'error');

                    const openConfig = window.HotelConfirm
                        ? await window.HotelConfirm.ask({
                            title: 'Chưa in được biên lai',
                            message: message + ' Mở trang cấu hình máy in để kiểm tra?',
                            confirmText: 'Mở trang Máy in'
                        })
                        : true;

                    if (openConfig) {
                        window.location.href = '/MayIn';
                    }
                    return;
                }

                if (window.HotelToast) {
                    window.HotelToast.show(payload.message || 'Đã gửi lệnh in tới máy in.', 'success');
                }
            } catch {
                if (window.HotelToast) window.HotelToast.show('Lỗi kết nối đến máy chủ.', 'error');
            } finally {
                printBtn.disabled = false;
                printBtn.textContent = originalLabel;
            }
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
