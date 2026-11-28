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

    const quickBar = document.getElementById('vsQuickFilters');
    const quickEmpty = document.getElementById('vsQuickEmpty');
    if (quickBar) {
        const chips = quickBar.querySelectorAll('.vs-quick-chip');
        const roomRows = document.querySelectorAll('#vsMobileList .vs-mobile-card, .ops-table tbody .ops-row');

        function applyQuickFilter(mode) {
            chips.forEach(function (c) {
                c.classList.toggle('is-active', c.dataset.vsFilter === mode);
            });

            let visibleCount = 0;
            roomRows.forEach(function (el) {
                const status = el.dataset.status || '';
                const tang = el.dataset.tang || '';
                let match = true;
                if (mode === 'priority') {
                    match = status === '3' || status === '4';
                } else if (mode.startsWith('status-')) {
                    match = status === mode.slice(7);
                } else if (mode.startsWith('floor-')) {
                    match = tang === mode.slice(6);
                }
                el.classList.toggle('d-none', !match);
                if (match && el.classList.contains('vs-mobile-card')) {
                    visibleCount++;
                }
            });

            if (visibleCount === 0) {
                document.querySelectorAll('.ops-table tbody .ops-row').forEach(function (el) {
                    if (!el.classList.contains('d-none')) visibleCount++;
                });
            }
            if (quickEmpty) {
                quickEmpty.classList.toggle('d-none', visibleCount > 0 || roomRows.length === 0);
            }
        }

        chips.forEach(function (chip) {
            chip.addEventListener('click', function () {
                applyQuickFilter(chip.dataset.vsFilter || 'all');
            });
        });
    }
})();
