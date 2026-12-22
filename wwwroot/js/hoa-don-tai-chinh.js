// @ts-nocheck
(function () {
    function init() {
        const printBtn = document.getElementById('btnPrintHoaDon');
        if (printBtn) {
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
                    fd.append('id', invoiceId);
                    const payload = await window.HotelApi.post('/api/mayin/in-bien-lai', fd);

                    if (!payload || !payload.success) {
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
                const payload = await window.HotelApi.post(form.getAttribute('action') || form.action, new FormData(form));
                if (!payload || !payload.success) {
                    if (errBox) {
                        errBox.textContent = (payload && payload.message) ? payload.message : 'Thao tác thất bại.';
                        errBox.classList.remove('d-none');
                    }
                    return;
                }
                if (window.HotelToast) window.HotelToast.show(payload.message || 'Thao tác thành công.', 'success');
                if (payload.data && typeof payload.data === 'string' && payload.data !== '00000000-0000-0000-0000-000000000000') {
                    await window.HotelApi.syncContent('/HoaDonTaiChinh/ChiTiet/' + encodeURIComponent(payload.data));
                    return;
                }
                await window.HotelApi.syncContent();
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
    }

    init();
    document.addEventListener('hotel:content-synced', init);
})();
