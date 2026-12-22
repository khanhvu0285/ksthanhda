// @ts-nocheck
(function () {
    function init() {
        const filterForm = document.getElementById('veSinhFilterForm');
        if (filterForm) {
            filterForm.querySelectorAll('select').forEach(function (el) {
                el.addEventListener('change', function () { filterForm.requestSubmit(); });
            });
        }

        const globalErr = document.getElementById('vsGlobalError');

        document.querySelectorAll('.js-vs-change-status').forEach(function (btn) {
            btn.addEventListener('click', async function () {
                if (globalErr) { globalErr.textContent = ''; globalErr.classList.add('d-none'); }
                const phongId = btn.dataset.phongid;
                const trangThaiMoi = btn.dataset.trangthai;
                if (!phongId || !trangThaiMoi) return;

                const fd = new FormData();
                fd.append('PhongId', phongId);
                fd.append('TrangThaiMoi', trangThaiMoi);
                fd.append('HanhDongNguon', 'BuongPhongVeSinh');
                fd.append('GhiChu', 'Cập nhật từ màn hình Vệ sinh & Đối soát');

                btn.disabled = true;
                try {
                    const payload = await window.HotelApi.post('/api/phong/change-status', fd);
                    if (!payload || !payload.success) {
                        if (globalErr) {
                            globalErr.textContent = (payload && payload.message) ? payload.message : 'Không thể đổi trạng thái phòng.';
                            globalErr.classList.remove('d-none');
                        }
                        return;
                    }
                    if (window.HotelToast) window.HotelToast.show(payload.message || 'Cập nhật trạng thái phòng thành công.', 'success');
                    await window.HotelApi.syncContent();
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
                    const payload = await window.HotelApi.post(form.getAttribute('action') || '/api/canhbao/baobatthuong', new FormData(form));
                    if (!payload || !payload.success) {
                        if (errBox) {
                            errBox.textContent = (payload && payload.message) ? payload.message : 'Không thể gửi cảnh báo.';
                            errBox.classList.remove('d-none');
                        }
                        return;
                    }
                    if (modal) modal.hide();
                    if (window.HotelToast) window.HotelToast.show(payload.message || 'Đã gửi cảnh báo đối soát thành công.', 'success');
                    await window.HotelApi.syncContent();
                } finally {
                    if (submitBtn) submitBtn.disabled = false;
                }
            });
        }

        const svcModalEl = document.getElementById('serviceModal');
        const svcForm = document.getElementById('serviceForm');
        const svcErrBox = document.getElementById('serviceError');
        const svcSubmitBtn = document.getElementById('serviceSubmitBtn');
        const svcPhongId = document.getElementById('svPhongId');
        const svcPhongLabel = document.getElementById('svPhongLabel');
        const svcQtyInput = document.getElementById('svSoLuong');
        const svcMinusBtn = document.getElementById('svMinus');
        const svcPlusBtn = document.getElementById('svPlus');
        const svcTotalEl = document.getElementById('svTotal');
        const svcGhiChuEl = document.getElementById('svGhiChu');
        const svcModal = (bs && bs.Modal && svcModalEl) ? bs.Modal.getOrCreateInstance(svcModalEl) : null;

        function updateServiceTotal() {
            if (!svcTotalEl || !svcForm) return;
            const checked = svcForm.querySelector('input[name="DichVuId"]:checked');
            const gia = checked ? Number(checked.dataset.gia || 0) : 0;
            const qty = svcQtyInput ? Math.max(1, Number(svcQtyInput.value || 1)) : 1;
            const total = Math.round(gia * qty);
            svcTotalEl.textContent = (Number.isFinite(total) ? total : 0).toLocaleString('vi-VN') + ' đ';
        }

        if (svcForm) {
            svcForm.querySelectorAll('input[name="DichVuId"]').forEach(function (radio) {
                radio.addEventListener('change', updateServiceTotal);
            });
        }

        if (svcMinusBtn && svcQtyInput) {
            svcMinusBtn.addEventListener('click', function () {
                const cur = Number(svcQtyInput.value || 1);
                svcQtyInput.value = String(Math.max(1, cur - 1));
                updateServiceTotal();
            });
        }

        if (svcPlusBtn && svcQtyInput) {
            svcPlusBtn.addEventListener('click', function () {
                const cur = Number(svcQtyInput.value || 1);
                svcQtyInput.value = String(Math.min(999, cur + 1));
                updateServiceTotal();
            });
        }

        if (svcQtyInput) {
            svcQtyInput.addEventListener('input', updateServiceTotal);
            svcQtyInput.addEventListener('change', function () {
                const cur = Number(svcQtyInput.value || 1);
                svcQtyInput.value = String(Math.min(999, Math.max(1, Number.isFinite(cur) ? Math.round(cur) : 1)));
                updateServiceTotal();
            });
        }

        document.querySelectorAll('.js-open-service').forEach(function (btn) {
            btn.addEventListener('click', function () {
                if (svcErrBox) { svcErrBox.textContent = ''; svcErrBox.classList.add('d-none'); }
                if (svcPhongId) svcPhongId.value = btn.dataset.phongid || '';
                if (svcPhongLabel) svcPhongLabel.textContent = 'Phòng P.' + (btn.dataset.phongso || '---');
                if (svcQtyInput) svcQtyInput.value = '1';
                if (svcGhiChuEl) svcGhiChuEl.value = '';
                if (svcForm) {
                    svcForm.querySelectorAll('input[name="DichVuId"]').forEach(function (r) { r.checked = false; });
                }
                updateServiceTotal();
                if (svcModal) svcModal.show();
            });
        });

        if (svcForm) {
            svcForm.addEventListener('submit', async function (e) {
                e.preventDefault();
                if (svcErrBox) { svcErrBox.textContent = ''; svcErrBox.classList.add('d-none'); }
                if (svcSubmitBtn) svcSubmitBtn.disabled = true;
                try {
                    const payload = await window.HotelApi.post(svcForm.getAttribute('action') || '/api/canhbao/themdichvu', new FormData(svcForm));
                    if (!payload || !payload.success) {
                        if (svcErrBox) {
                            svcErrBox.textContent = (payload && payload.message) ? payload.message : 'Không thể ghi nhận dịch vụ.';
                            svcErrBox.classList.remove('d-none');
                        }
                        return;
                    }
                    if (svcModal) svcModal.hide();
                    if (window.HotelToast) window.HotelToast.show(payload.message || 'Đã ghi dịch vụ vào phiếu tính tiền.', 'success');
                    await window.HotelApi.syncContent();
                } finally {
                    if (svcSubmitBtn) svcSubmitBtn.disabled = false;
                }
            });
        }
    }

    init();
    document.addEventListener('hotel:content-synced', init);
})();
