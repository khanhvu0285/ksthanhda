// @ts-nocheck
(function () {
    function init() {
        const filterForm = document.getElementById('canhBaoFilterForm');
        if (filterForm) {
            filterForm.querySelectorAll('select').forEach(function (el) {
                el.addEventListener('change', function () { filterForm.requestSubmit(); });
            });
        }

        const globalErr = document.getElementById('cbGlobalError');
        const quetForm = document.getElementById('quetDoiSoatForm');
        const quetBtn = document.getElementById('quetDoiSoatBtn');

        if (quetForm) {
            quetForm.addEventListener('submit', async function (e) {
                e.preventDefault();
                if (globalErr) { globalErr.textContent = ''; globalErr.classList.add('d-none'); }
                if (quetBtn) quetBtn.disabled = true;
                try {
                    const payload = await window.HotelApi.post(quetForm.getAttribute('action') || '/api/canhbao/quetdoisoat');
                    if (!payload || !payload.success) {
                        if (globalErr) {
                            globalErr.textContent = (payload && payload.message) ? payload.message : 'Không thể quét đối soát.';
                            globalErr.classList.remove('d-none');
                        }
                        return;
                    }
                    if (window.HotelToast) window.HotelToast.show(payload.message || 'Đã hoàn tất quét đối soát.', 'success');
                    await window.HotelApi.syncContent();
                } finally {
                    if (quetBtn) quetBtn.disabled = false;
                }
            });
        }

        const bs = window.bootstrap;
        const modalEl = document.getElementById('xuLyCanhBaoModal');
        const form = document.getElementById('xuLyCanhBaoForm');
        const errBox = document.getElementById('xuLyCanhBaoError');
        const submitBtn = document.getElementById('xuLyCanhBaoSubmitBtn');
        const modal = (bs && bs.Modal && modalEl) ? bs.Modal.getOrCreateInstance(modalEl) : null;

        document.querySelectorAll('.js-open-resolve-alert').forEach(function (btn) {
            btn.addEventListener('click', function () {
                if (errBox) { errBox.textContent = ''; errBox.classList.add('d-none'); }
                document.getElementById('xlCanhBaoId').value = btn.dataset.id || '';
                document.getElementById('xlSoPhong').textContent = btn.dataset.roomlabel || ('P.' + (btn.dataset.sophong || ''));
                document.getElementById('xlMoTaBox').textContent = btn.dataset.mota || '';
                document.getElementById('xlGhiChu').value = '';
                if (modal) modal.show();
            });
        });

        if (form) {
            form.addEventListener('submit', async function (e) {
                e.preventDefault();
                if (errBox) { errBox.textContent = ''; errBox.classList.add('d-none'); }
                if (submitBtn) submitBtn.disabled = true;
                try {
                    const payload = await window.HotelApi.post(form.getAttribute('action') || '/api/canhbao/xuly', new FormData(form));
                    if (!payload || !payload.success) {
                        if (errBox) {
                            errBox.textContent = (payload && payload.message) ? payload.message : 'Không thể xử lý cảnh báo.';
                            errBox.classList.remove('d-none');
                        }
                        return;
                    }
                    if (modal) modal.hide();
                    if (window.HotelToast) window.HotelToast.show(payload.message || 'Đã xử lý cảnh báo đối soát.', 'success');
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
