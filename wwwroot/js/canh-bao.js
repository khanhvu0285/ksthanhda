// @ts-nocheck
(function () {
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
                const res = await fetch(quetForm.action, {
                    method: 'POST',
                    body: new FormData(quetForm),
                    headers: { 'X-Requested-With': 'XMLHttpRequest' }
                });
                const payload = await res.json().catch(function () { return null; });
                if (!res.ok || !payload || !payload.success) {
                    if (globalErr) {
                        globalErr.textContent = (payload && payload.message) ? payload.message : 'Không thể quét đối soát.';
                        globalErr.classList.remove('d-none');
                    }
                    return;
                }
                window.location.reload();
            } catch {
                if (globalErr) {
                    globalErr.textContent = 'Lỗi kết nối đến máy chủ.';
                    globalErr.classList.remove('d-none');
                }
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
                const res = await fetch(form.action, {
                    method: 'POST',
                    body: new FormData(form),
                    headers: { 'X-Requested-With': 'XMLHttpRequest' }
                });
                const payload = await res.json().catch(function () { return null; });
                if (!res.ok || !payload || !payload.success) {
                    if (errBox) {
                        errBox.textContent = (payload && payload.message) ? payload.message : 'Không thể xử lý cảnh báo.';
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
                if (submitBtn) submitBtn.disabled = false;
            }
        });
    }
})();
