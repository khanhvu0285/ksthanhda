// @ts-nocheck
(function () {
    const bs = window.bootstrap;

    function fmtMoney(val) {
        return Number(val || 0).toLocaleString('vi-VN') + ' đ';
    }

    function createController() {
        const coModalEl = document.getElementById('checkOutModal');
        const coForm = document.getElementById('checkOutForm');
        const coError = document.getElementById('checkOutError');
        const coBtn = document.getElementById('checkOutSubmitBtn');
        if (!coModalEl || !coForm || !bs || !bs.Modal) return null;

        const coModal = bs.Modal.getOrCreateInstance(coModalEl);
        const coInvoiceCtrl = window.HotelCompanyInvoice
            ? window.HotelCompanyInvoice.bind({ checkboxId: 'coXuatHoaDon', prefix: 'co' })
            : null;

        const phuThuEl = document.getElementById('coPhuThuQuaGio');
        const thuThemEl = document.getElementById('coThuThem');
        let baseDebt = 0;
        let previewSeq = 0;

        if (phuThuEl && thuThemEl) {
            phuThuEl.addEventListener('input', function () {
                const extra = Number(phuThuEl.value || 0);
                thuThemEl.value = String(Math.max(0, baseDebt + extra));
            });
        }

        async function openForStay(info) {
            if (coError) { coError.textContent = ''; coError.classList.add('d-none'); }
            const luuTruId = (info && info.luuTruId) || '';
            baseDebt = Number((info && info.conNo) || 0);

            document.getElementById('coLuuTruId').value = luuTruId;
            document.getElementById('coRoomLabel').textContent = (info && info.roomLabel) || ('P.' + ((info && info.soPhong) || ''));
            document.getElementById('coGuestLabel').textContent = (info && info.tenKhach) || '---';
            document.getElementById('coConNoLabel').textContent = fmtMoney(baseDebt);
            if (phuThuEl) phuThuEl.value = '0';
            if (thuThemEl) thuThemEl.value = String(Math.max(0, baseDebt));
            document.getElementById('coGhiChu').value = '';

            const durationEl = document.getElementById('coDurationLabel');
            const breakdownEl = document.getElementById('coBreakdownLabel');
            const paidEl = document.getElementById('coPaidLabel');
            const overtimeEl = document.getElementById('coOvertimeHint');
            if (durationEl) durationEl.textContent = 'Đang đồng bộ thời gian thực...';
            if (breakdownEl) breakdownEl.textContent = '---';
            if (paidEl) paidEl.textContent = '---';
            if (overtimeEl) { overtimeEl.textContent = ''; overtimeEl.classList.add('d-none'); }

            const cb = document.getElementById('coXuatHoaDon');
            if (cb) cb.checked = !!(info && info.xuatHoaDon);
            if (coInvoiceCtrl) coInvoiceCtrl.setValues({ tenDonVi: '', maSoThue: '', diaChi: '', emailNhan: '' });

            coModal.show();
            if (!luuTruId) return;

            const reqSeq = ++previewSeq;
            try {
                const res = await fetch('/LuuTru/CheckOutPreview?luuTruId=' + encodeURIComponent(luuTruId), {
                    method: 'GET',
                    headers: { 'X-Requested-With': 'XMLHttpRequest' }
                });
                const payload = await res.json().catch(function () { return null; });
                if (reqSeq !== previewSeq || !res.ok || !payload || !payload.success || !payload.data) return;

                const d = payload.data;
                baseDebt = Number(d.conNo || 0);
                const suggestedSurcharge = Number(d.goiYPhuThuQuaGio || 0);

                document.getElementById('coRoomLabel').textContent = d.roomLabel || document.getElementById('coRoomLabel').textContent;
                document.getElementById('coGuestLabel').textContent = d.tenKhachHang || document.getElementById('coGuestLabel').textContent;

                if (cb) cb.checked = !!d.coXuatHoaDon;
                if (coInvoiceCtrl) {
                    coInvoiceCtrl.setValues({
                        tenDonVi: d.tenDonVi || '',
                        maSoThue: d.maSoThue || '',
                        diaChi: d.diaChi || '',
                        emailNhan: d.emailNhan || ''
                    });
                }

                if (durationEl) {
                    durationEl.textContent = (d.hinhThucThueText || '') + ' • Đã ở ' + (d.thoiGianDaO || '---')
                        + ' (Tính ' + (d.soLuongTinhTien || 1) + ' ' + (d.donViText || 'ngày') + ')';
                }
                if (breakdownEl) {
                    breakdownEl.textContent = fmtMoney(d.tienPhongTamTinh) + ' / ' + fmtMoney(d.tienDichVuKhac);
                }
                if (paidEl) paidEl.textContent = fmtMoney(d.tongDaThu);
                document.getElementById('coConNoLabel').textContent = fmtMoney(baseDebt);

                if (overtimeEl) {
                    if (d.isOvertime) {
                        let msg = 'Quá giờ dự kiến: ' + (d.quaGioText || '');
                        if (suggestedSurcharge > 0) {
                            msg += ' • Gợi ý phụ thu: ' + fmtMoney(suggestedSurcharge);
                        }
                        overtimeEl.textContent = msg;
                        overtimeEl.classList.remove('d-none');
                    } else {
                        overtimeEl.textContent = '';
                        overtimeEl.classList.add('d-none');
                    }
                }

                if (phuThuEl) phuThuEl.value = String(Math.max(0, suggestedSurcharge));
                if (thuThemEl) thuThemEl.value = String(Math.max(0, baseDebt + suggestedSurcharge));
            } catch {
                if (durationEl) durationEl.textContent = 'Không thể làm mới tạm tính, dùng số liệu hiện tại.';
            }
        }

        coForm.addEventListener('submit', async function (e) {
            e.preventDefault();
            if (coError) { coError.textContent = ''; coError.classList.add('d-none'); }
            if (coBtn) coBtn.disabled = true;
            try {
                const res = await fetch(coForm.action, {
                    method: 'POST',
                    body: new FormData(coForm),
                    headers: { 'X-Requested-With': 'XMLHttpRequest' }
                });
                const payload = await res.json().catch(function () { return null; });
                if (!res.ok || !payload || !payload.success) {
                    if (coError) {
                        coError.textContent = (payload && payload.message) ? payload.message : 'Thao tác trả phòng thất bại.';
                        coError.classList.remove('d-none');
                    }
                    return;
                }
                window.location.reload();
            } catch {
                if (coError) {
                    coError.textContent = 'Lỗi kết nối đến máy chủ.';
                    coError.classList.remove('d-none');
                }
            } finally {
                if (coBtn) coBtn.disabled = false;
            }
        });

        return { openForStay: openForStay };
    }

    let instance = null;

    window.HotelCheckOutModal = {
        bind: function (selector) {
            if (!instance) instance = createController();
            if (!instance) return;
            document.querySelectorAll(selector || '.js-open-checkout').forEach(function (btn) {
                if (btn.dataset.coBound === '1') return;
                btn.dataset.coBound = '1';
                btn.addEventListener('click', function () {
                    instance.openForStay({
                        luuTruId: btn.dataset.id || '',
                        soPhong: btn.dataset.sophong || '',
                        roomLabel: btn.dataset.roomlabel || '',
                        tenKhach: btn.dataset.tenkhach || '',
                        conNo: Number(btn.dataset.conno || 0),
                        xuatHoaDon: btn.dataset.xuathd === 'true'
                    });
                });
            });
        },
        open: function (info) {
            if (!instance) instance = createController();
            if (instance) instance.openForStay(info);
        }
    };
})();
