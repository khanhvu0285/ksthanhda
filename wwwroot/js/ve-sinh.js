// @ts-nocheck
(function () {
    const filterForm = document.getElementById('veSinhFilterForm');
    if (filterForm) {
        filterForm.querySelectorAll('select').forEach(function (el) {
            el.addEventListener('change', function () { filterForm.requestSubmit(); });
        });
    }

    const globalErr = document.getElementById('vsGlobalError');
    const tokenForm = document.getElementById('vsStatusTokenForm');
    const tokenEl = tokenForm ? tokenForm.querySelector('input[name="__RequestVerificationToken"]') : null;

    document.querySelectorAll('.js-vs-change-status').forEach(function (btn) {
        btn.addEventListener('click', async function () {
            if (globalErr) { globalErr.textContent = ''; globalErr.classList.add('d-none'); }
            const phongId = btn.dataset.phongid;
            const trangThaiMoi = btn.dataset.trangthai;
            if (!phongId || !trangThaiMoi) return;

            const fd = new FormData();
            if (tokenEl) fd.append('__RequestVerificationToken', tokenEl.value);
            fd.append('PhongId', phongId);
            fd.append('TrangThaiMoi', trangThaiMoi);
            fd.append('HanhDongNguon', 'BuongPhongVeSinh');
            fd.append('GhiChu', 'Cập nhật từ màn hình Vệ sinh & Đối soát');

            btn.disabled = true;
            try {
                const res = await fetch('/Phong/ChangeStatus', {
                    method: 'POST',
                    body: fd,
                    headers: { 'X-Requested-With': 'XMLHttpRequest' }
                });
                const payload = await res.json().catch(function () { return null; });
                if (!res.ok || !payload || !payload.success) {
                    if (globalErr) {
                        globalErr.textContent = (payload && payload.message) ? payload.message : 'Không thể đổi trạng thái phòng.';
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
                btn.disabled = false;
            }
        });
    });

    const bs = window.bootstrap;
    const modalEl = document.getElementById('reportAnomalyModal');
    const form = document.getElementById('reportAnomalyForm');
    const errBox = document.getElementById('reportAnomalyError');
    const submitBtn = document.getElementById('reportAnomalySubmitBtn');
    const modal = (bs && bs.Modal && modalEl) ? bs.Modal.getOrCreateInstance(modalEl) : null;

    document.querySelectorAll('.js-open-report-anomaly').forEach(function (btn) {
        btn.addEventListener('click', function () {
            if (errBox) { errBox.textContent = ''; errBox.classList.add('d-none'); }
            const sel = document.getElementById('raPhongId');
            const moTa = document.getElementById('raMoTa');
            if (sel) sel.value = btn.dataset.phongid || '';
            if (moTa) moTa.value = '';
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
                        errBox.textContent = (payload && payload.message) ? payload.message : 'Không thể gửi cảnh báo.';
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

    // ---------- Ghi dịch vụ vào phiếu ----------
    const svcModalEl = document.getElementById('serviceModal');
    const svcForm = document.getElementById('serviceForm');
    const svcError = document.getElementById('serviceError');
    const svcSubmitBtn = document.getElementById('serviceSubmitBtn');
    const svcModal = (bs && bs.Modal && svcModalEl) ? bs.Modal.getOrCreateInstance(svcModalEl) : null;
    const svcPhongId = document.getElementById('svPhongId');
    const svcPhongLabel = document.getElementById('svPhongLabel');
    const svcQty = document.getElementById('svSoLuong');
    const svcTotal = document.getElementById('svTotal');
    const svcMinus = document.getElementById('svMinus');
    const svcPlus = document.getElementById('svPlus');

    function svcSelectedPrice() {
        if (!svcForm) return 0;
        const checked = svcForm.querySelector('input[name="DichVuId"]:checked');
        return checked ? Number(checked.dataset.gia || 0) : 0;
    }

    function svcRefreshTotal() {
        if (!svcTotal) return;
        const qty = Math.max(1, Math.floor(Number(svcQty ? svcQty.value : 1) || 1));
        const amount = Math.round(svcSelectedPrice() * qty);
        svcTotal.textContent = amount.toLocaleString('vi-VN') + ' đ';
    }

    function svcShowError(msg) {
        if (!svcError) return;
        svcError.textContent = msg || 'Có lỗi xảy ra.';
        svcError.classList.remove('d-none');
    }

    document.querySelectorAll('.js-open-service').forEach(function (btn) {
        btn.addEventListener('click', function () {
            if (!svcForm) return;
            svcForm.reset();
            if (svcQty) svcQty.value = '1';
            if (svcPhongId) svcPhongId.value = btn.dataset.phongid || '';
            if (svcPhongLabel) svcPhongLabel.textContent = 'P.' + (btn.dataset.phongso || '—');
            if (svcError) { svcError.textContent = ''; svcError.classList.add('d-none'); }
            svcRefreshTotal();
            if (svcModal) svcModal.show();
        });
    });

    if (svcForm) {
        svcForm.addEventListener('change', function (e) {
            if (e.target && e.target.name === 'DichVuId') svcRefreshTotal();
        });
    }

    if (svcQty) {
        svcQty.addEventListener('input', svcRefreshTotal);
    }

    if (svcMinus && svcQty) {
        svcMinus.addEventListener('click', function () {
            svcQty.value = String(Math.max(1, (Math.floor(Number(svcQty.value) || 1)) - 1));
            svcRefreshTotal();
        });
    }

    if (svcPlus && svcQty) {
        svcPlus.addEventListener('click', function () {
            svcQty.value = String(Math.min(999, (Math.floor(Number(svcQty.value) || 1)) + 1));
            svcRefreshTotal();
        });
    }

    if (svcForm) {
        svcForm.addEventListener('submit', async function (e) {
            e.preventDefault();
            if (svcError) { svcError.textContent = ''; svcError.classList.add('d-none'); }

            const checked = svcForm.querySelector('input[name="DichVuId"]:checked');
            if (!checked) {
                svcShowError('Vui lòng chọn dịch vụ đã sử dụng.');
                return;
            }

            if (svcSubmitBtn) svcSubmitBtn.disabled = true;
            try {
                const res = await fetch(svcForm.action, {
                    method: 'POST',
                    body: new FormData(svcForm),
                    headers: { 'X-Requested-With': 'XMLHttpRequest' }
                });
                const payload = await res.json().catch(function () { return null; });
                if (!res.ok || !payload || !payload.success) {
                    svcShowError((payload && payload.message) ? payload.message : 'Không thể ghi dịch vụ.');
                    return;
                }
                window.location.reload();
            } catch {
                svcShowError('Lỗi kết nối đến máy chủ.');
            } finally {
                if (svcSubmitBtn) svcSubmitBtn.disabled = false;
            }
        });
    }
})();
