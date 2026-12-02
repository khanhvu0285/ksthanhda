// @ts-nocheck
(function () {
    const FLOOR_TAB_KEY = 'hotel.phong.activeFloorTab';
    const floorTabsWrap = document.getElementById('phongFloorTabs');
    const floorPanels = Array.from(document.querySelectorAll('.phong-floor[data-floor]'));

    function getActiveFloorTab() {
        const activeBtn = floorTabsWrap ? floorTabsWrap.querySelector('.phong-floor-tab.is-active') : null;
        return activeBtn ? activeBtn.dataset.floorTab : null;
    }

    function activateFloorTab(tabKey, persist) {
        if (!floorTabsWrap || floorPanels.length === 0) return;
        const buttons = Array.from(floorTabsWrap.querySelectorAll('.phong-floor-tab[data-floor-tab]'));
        const matchedBtn = buttons.find(function (b) { return b.dataset.floorTab === tabKey; }) || buttons[0];
        if (!matchedBtn) return;

        const targetKey = matchedBtn.dataset.floorTab;
        buttons.forEach(function (btn) {
            const active = btn === matchedBtn;
            btn.classList.toggle('is-active', active);
            btn.setAttribute('aria-selected', active ? 'true' : 'false');
        });

        floorPanels.forEach(function (panel) {
            const show = targetKey === 'all' || panel.dataset.floor === targetKey;
            panel.classList.toggle('d-none', !show);
        });

        if (persist) {
            try {
                window.sessionStorage.setItem(FLOOR_TAB_KEY, targetKey);
            } catch {
                // Ignore storage quota / private mode errors.
            }
        }
    }

    if (floorTabsWrap && floorPanels.length > 0) {
        let savedTab = null;
        try {
            savedTab = window.sessionStorage.getItem(FLOOR_TAB_KEY);
        } catch {
            savedTab = null;
        }
        if (savedTab) {
            activateFloorTab(savedTab, false);
        }

        floorTabsWrap.querySelectorAll('.phong-floor-tab[data-floor-tab]').forEach(function (btn) {
            btn.addEventListener('click', function () {
                activateFloorTab(btn.dataset.floorTab, true);
            });
        });
    }

    const filterForm = document.getElementById('phongFilterForm');
    if (filterForm) {
        filterForm.querySelectorAll('select').forEach(function (selectEl) {
            selectEl.addEventListener('change', function () {
                filterForm.requestSubmit();
            });
        });
    }

    const bs = window.bootstrap;
    if (!bs || !bs.Modal) {
        return;
    }

    const saveModalEl = document.getElementById('savePhongModal');
    const saveForm = document.getElementById('savePhongForm');
    const saveError = document.getElementById('savePhongError');
    const saveSubmitBtn = document.getElementById('savePhongSubmitBtn');

    const deleteModalEl = document.getElementById('deletePhongModal');
    const deleteForm = document.getElementById('deletePhongForm');
    const deleteError = document.getElementById('deletePhongError');
    const deleteSubmitBtn = document.getElementById('deletePhongSubmitBtn');

    const statusModalEl = document.getElementById('changeStatusModal');
    const statusForm = document.getElementById('changeStatusForm');
    const statusError = document.getElementById('changeStatusError');
    const statusSubmitBtn = document.getElementById('changeStatusSubmitBtn');

    const historyModalEl = document.getElementById('historyPhongModal');
    const historyError = document.getElementById('historyPhongError');
    const historyLoading = document.getElementById('historyPhongLoading');
    const historyBody = document.getElementById('historyPhongTableBody');

    const saveModal = saveModalEl ? bs.Modal.getOrCreateInstance(saveModalEl) : null;
    const deleteModal = deleteModalEl ? bs.Modal.getOrCreateInstance(deleteModalEl) : null;
    const statusModal = statusModalEl ? bs.Modal.getOrCreateInstance(statusModalEl) : null;
    const historyModal = historyModalEl ? bs.Modal.getOrCreateInstance(historyModalEl) : null;

    function showError(box, message) {
        if (!box) return;
        box.textContent = message || 'Có lỗi xảy ra.';
        box.classList.remove('d-none');
    }

    function hideError(box) {
        if (!box) return;
        box.textContent = '';
        box.classList.add('d-none');
    }

    function setValue(id, value) {
        const el = document.getElementById(id);
        if (el) el.value = value ?? '';
    }

    function setText(id, value) {
        const el = document.getElementById(id);
        if (el) el.textContent = value ?? '';
    }

    document.querySelectorAll('.js-open-create-phong').forEach(function (btn) {
        btn.addEventListener('click', function () {
            hideError(saveError);
            setText('savePhongModalTitle', 'Thêm phòng mới');
            setValue('savePhongId', '');
            setValue('saveSoPhong', '');
            const activeFloor = getActiveFloorTab();
            setValue('saveTang', activeFloor && activeFloor !== 'all' ? activeFloor : '1');
            setValue('saveLoaiPhongId', '');
            setValue('saveTrangThaiPhong', '0');
            setValue('savePhongGhiChu', '');
            if (saveModal) saveModal.show();
        });
    });

    document.querySelectorAll('.js-open-edit-phong').forEach(function (btn) {
        btn.addEventListener('click', function () {
            hideError(saveError);
            const roomLabel = btn.dataset.roomlabel || ('P.' + (btn.dataset.sophong || ''));
            setText('savePhongModalTitle', 'Cập nhật phòng ' + roomLabel);
            setValue('savePhongId', btn.dataset.id);
            setValue('saveSoPhong', btn.dataset.sophong);
            setValue('saveTang', btn.dataset.tang || '1');
            setValue('saveLoaiPhongId', btn.dataset.loaiphongid);
            setValue('saveTrangThaiPhong', btn.dataset.trangthai || '0');
            setValue('savePhongGhiChu', btn.dataset.ghichu);
            if (saveModal) saveModal.show();
        });
    });

    document.querySelectorAll('.js-open-delete-phong').forEach(function (btn) {
        btn.addEventListener('click', function () {
            hideError(deleteError);
            setValue('deletePhongId', btn.dataset.id);
            setText('deletePhongLabel', btn.dataset.roomlabel || ('P.' + (btn.dataset.sophong || '')));
            if (deleteModal) deleteModal.show();
        });
    });

    document.querySelectorAll('.js-open-status-modal').forEach(function (btn) {
        btn.addEventListener('click', function () {
            hideError(statusError);
            setValue('statusPhongId', btn.dataset.id);
            setText('statusPhongLabel', btn.dataset.roomlabel || ('P.' + (btn.dataset.sophong || '')));
            setValue('statusGhiChu', '');

            const selectEl = document.getElementById('statusTrangThaiMoi');
            if (selectEl) {
                const currentStatus = btn.dataset.trangthai || '';
                const hasOption = Array.from(selectEl.options).some(function (opt) {
                    return opt.value === currentStatus;
                });
                if (hasOption) {
                    selectEl.value = currentStatus;
                } else if (selectEl.options.length > 0) {
                    selectEl.selectedIndex = 0;
                }
            }

            if (statusModal) statusModal.show();
        });
    });

    function createCell(text, className) {
        const td = document.createElement('td');
        if (className) td.className = className;
        td.textContent = text;
        return td;
    }

    document.querySelectorAll('.js-open-history-modal').forEach(function (btn) {
        btn.addEventListener('click', async function () {
            hideError(historyError);
            if (historyBody) historyBody.innerHTML = '';
            setText('historyPhongLabel', btn.dataset.sophong || 'Phòng');
            if (historyLoading) historyLoading.classList.remove('d-none');
            if (historyModal) historyModal.show();

            const baseUrl = btn.dataset.historyurl || '/Phong/History';
            const phongId = btn.dataset.phongid || '';
            const url = phongId ? baseUrl + '?phongId=' + encodeURIComponent(phongId) : baseUrl;

            try {
                const response = await fetch(url, {
                    method: 'GET',
                    headers: { 'X-Requested-With': 'XMLHttpRequest' }
                });
                const payload = await response.json();
                if (!response.ok || !payload || !payload.success) {
                    showError(historyError, (payload && payload.message) ? payload.message : 'Không thể tải lịch sử.');
                    return;
                }

                const items = Array.isArray(payload.data) ? payload.data : [];
                if (!historyBody) return;

                if (items.length === 0) {
                    const emptyRow = document.createElement('tr');
                    const emptyCell = createCell('Chưa có lịch sử chuyển trạng thái.', 'text-center text-muted py-3');
                    emptyCell.colSpan = 8;
                    emptyRow.appendChild(emptyCell);
                    historyBody.appendChild(emptyRow);
                    return;
                }

                items.forEach(function (row, idx) {
                    const tr = document.createElement('tr');
                    tr.appendChild(createCell(String(idx + 1), 'text-muted'));
                    tr.appendChild(createCell(row.createDateText || '---', 'small text-nowrap'));
                    tr.appendChild(createCell(row.roomLabel || ('P.' + (row.soPhong || '---')), 'fw-semibold'));
                    tr.appendChild(createCell(row.tuTrangThaiText || 'Khởi tạo', 'small'));
                    tr.appendChild(createCell(row.denTrangThaiText || '', 'small fw-semibold text-primary'));
                    tr.appendChild(createCell(row.hanhDongNguonText || '', 'small text-secondary'));
                    tr.appendChild(createCell(row.createBy || '---', 'small fw-medium'));
                    tr.appendChild(createCell(row.ghiChu || '', 'small text-muted'));
                    historyBody.appendChild(tr);
                });
            } catch {
                showError(historyError, 'Lỗi kết nối khi tải lịch sử trạng thái.');
            } finally {
                if (historyLoading) historyLoading.classList.add('d-none');
            }
        });
    });

    async function submitModalForm(form, errorBox, submitBtn, customFormData) {
        if (!form) return;
        hideError(errorBox);
        if (submitBtn) submitBtn.disabled = true;

        try {
            const response = await fetch(form.action, {
                method: 'POST',
                body: customFormData || new FormData(form),
                headers: {
                    'X-Requested-With': 'XMLHttpRequest'
                }
            });

            let payload = null;
            try {
                payload = await response.json();
            } catch {
                payload = null;
            }

            if (!response.ok || !payload || !payload.success) {
                const msg = (payload && payload.message)
                    ? payload.message
                    : (response.status === 403 ? 'Bạn không có quyền thực hiện thao tác này.' : 'Không thể xử lý yêu cầu.');
                showError(errorBox, msg);
                return;
            }

            if (form === saveForm) {
                const tangEl = document.getElementById('saveTang');
                if (tangEl && tangEl.value) {
                    try {
                        window.sessionStorage.setItem(FLOOR_TAB_KEY, tangEl.value.trim());
                    } catch {
                        // Ignore storage errors.
                    }
                }
            }

            window.location.reload();
        } catch {
            showError(errorBox, 'Lỗi kết nối đến máy chủ.');
        } finally {
            if (submitBtn) submitBtn.disabled = false;
        }
    }

    if (saveForm) {
        saveForm.addEventListener('submit', function (e) {
            e.preventDefault();
            submitModalForm(saveForm, saveError, saveSubmitBtn);
        });
    }

    if (deleteForm) {
        deleteForm.addEventListener('submit', function (e) {
            e.preventDefault();
            submitModalForm(deleteForm, deleteError, deleteSubmitBtn);
        });
    }

    if (statusForm) {
        statusForm.addEventListener('submit', function (e) {
            e.preventDefault();
            submitModalForm(statusForm, statusError, statusSubmitBtn);
        });
    }

    const psdModalEl = document.getElementById('phongStayDetailModal');
    const psdModal = psdModalEl ? bs.Modal.getOrCreateInstance(psdModalEl) : null;
    const psdError = document.getElementById('psdError');
    const psdLoading = document.getElementById('psdLoading');
    const psdContent = document.getElementById('psdContent');
    const psdSectionSelect = document.getElementById('psdSectionSelect');
    const psdGuestSelectWrap = document.getElementById('psdGuestSelectWrap');
    const psdGuestSelect = document.getElementById('psdGuestSelect');
    const psdStaySummary = document.getElementById('psdStaySummary');
    const psdGuestsPane = document.getElementById('psdGuestsPane');
    const psdServicesPane = document.getElementById('psdServicesPane');
    const psdFolioLink = document.getElementById('psdFolioLink');
    const psdCccdModalEl = document.getElementById('psdCccdModal');
    const psdCccdModal = psdCccdModalEl ? bs.Modal.getOrCreateInstance(psdCccdModalEl) : null;

    let currentStayData = null;

    function fmtMoney(val) {
        return Number(val || 0).toLocaleString('vi-VN') + ' đ';
    }

    function addSummaryRow(parent, label, value, valueClass) {
        const row = document.createElement('div');
        row.className = 'psd-summary-row';
        const lbl = document.createElement('span');
        lbl.textContent = label;
        const val = document.createElement('strong');
        if (valueClass) val.className = valueClass;
        val.textContent = value || '---';
        row.appendChild(lbl);
        row.appendChild(val);
        parent.appendChild(row);
    }

    function openStayCccdModal(g) {
        if (!psdCccdModal) return;
        setText('psdCccdName', g.hoTen || '');
        const bust = Date.now();
        const base = g.cccdImageUrl || '/KhachHang/AnhCccd';
        const setupSlot = function (imgId, emptyId, ok, isFront) {
            const img = document.getElementById(imgId);
            const emp = document.getElementById(emptyId);
            if (!img || !emp) return;
            if (ok && g.khachHangId) {
                img.src = base + '?khachHangId=' + encodeURIComponent(g.khachHangId) + '&matTruoc=' + (isFront ? 'true' : 'false') + '&t=' + bust;
                img.classList.remove('d-none');
                emp.classList.add('d-none');
            } else {
                img.removeAttribute('src');
                img.classList.add('d-none');
                emp.classList.remove('d-none');
            }
        };
        setupSlot('psdCccdFrontImg', 'psdCccdFrontEmpty', !!g.coCccdMatTruoc, true);
        setupSlot('psdCccdBackImg', 'psdCccdBackEmpty', !!g.coCccdMatSau, false);
        psdCccdModal.show();
    }

    if (psdCccdModalEl) {
        psdCccdModalEl.addEventListener('shown.bs.modal', function () {
            const backdrops = document.querySelectorAll('.modal-backdrop');
            if (backdrops.length > 1) {
                backdrops[backdrops.length - 1].style.zIndex = '1070';
            }
        });
        psdCccdModalEl.addEventListener('hidden.bs.modal', function () {
            if (document.querySelectorAll('.modal.show').length > 0) {
                document.body.classList.add('modal-open');
            }
        });
    }

    function renderGuestsPane(guests, selectedId) {
        if (!psdGuestsPane) return;
        psdGuestsPane.innerHTML = '';

        const filtered = (!selectedId || selectedId === 'all')
            ? guests
            : guests.filter(function (g) { return String(g.khachHangId || '') === selectedId; });

        if (filtered.length === 0) {
            const empty = document.createElement('div');
            empty.className = 'text-center text-muted py-4 border rounded-3 bg-light';
            empty.textContent = 'Chưa có thông tin khách hàng trong phòng này.';
            psdGuestsPane.appendChild(empty);
            return;
        }

        filtered.forEach(function (g, idx) {
            const card = document.createElement('div');
            card.className = 'psd-guest-card';

            const head = document.createElement('div');
            head.className = 'psd-guest-head';

            const left = document.createElement('div');
            left.className = 'd-flex align-items-center gap-2 flex-wrap';

            const nameEl = document.createElement('span');
            nameEl.className = 'fw-bold text-dark fs-6';
            nameEl.textContent = (idx + 1) + '. ' + (g.hoTen || '---');

            const roleEl = document.createElement('span');
            roleEl.className = g.laKhachChinh
                ? 'badge bg-primary-subtle text-primary-emphasis'
                : 'badge bg-light text-secondary border';
            roleEl.textContent = g.laKhachChinh ? 'Đại diện chính' : 'Khách đi cùng';

            left.appendChild(nameEl);
            left.appendChild(roleEl);
            head.appendChild(left);

            if (g.coCccdMatTruoc || g.coCccdMatSau) {
                const cccdBtn = document.createElement('button');
                cccdBtn.type = 'button';
                cccdBtn.className = 'btn btn-sm btn-outline-primary py-0 px-2';
                cccdBtn.textContent = 'Xem ảnh CCCD';
                cccdBtn.addEventListener('click', function () { openStayCccdModal(g); });
                head.appendChild(cccdBtn);
            }

            card.appendChild(head);

            const grid = document.createElement('div');
            grid.className = 'psd-guest-grid';

            const addField = function (label, val, fullWidth) {
                const box = document.createElement('div');
                if (fullWidth) box.style.gridColumn = '1 / -1';
                const lbl = document.createElement('div');
                lbl.className = 'psd-field-label';
                lbl.textContent = label;
                const valEl = document.createElement('div');
                valEl.className = 'psd-field-val';
                valEl.textContent = val || '---';
                box.appendChild(lbl);
                box.appendChild(valEl);
                grid.appendChild(box);
            };

            addField('Năm sinh', g.namSinh || '---');
            addField('Giới tính / Quốc tịch', (g.gioiTinhText || '---') + ' • ' + (g.quocTich || 'Việt Nam'));
            addField('Số điện thoại', g.soDienThoai || '---');
            addField('Số CCCD / Giấy tờ', g.soGiayTo || '---');
            if (g.ghiChu) {
                addField('Ghi chú', g.ghiChu, true);
            }

            card.appendChild(grid);
            psdGuestsPane.appendChild(card);
        });
    }

    function renderServicesPane(allItems, mode) {
        if (!psdServicesPane) return;
        psdServicesPane.innerHTML = '';

        const rows = mode === 'services'
            ? allItems.filter(function (x) { return !!x.isService; })
            : allItems;

        if (rows.length === 0) {
            const empty = document.createElement('div');
            empty.className = 'text-center text-muted py-4 border rounded-3 bg-light';
            empty.textContent = mode === 'services'
                ? 'Khách chưa sử dụng dịch vụ hoặc phụ thu phát sinh nào.'
                : 'Chưa có khoản phát sinh nào trên phiếu tính tiền phòng này.';
            psdServicesPane.appendChild(empty);
            return;
        }

        const totalAmount = rows.reduce(function (acc, r) { return acc + Number(r.thanhTien || 0); }, 0);

        const wrap = document.createElement('div');
        wrap.className = 'table-responsive border rounded-3';
        const tbl = document.createElement('table');
        tbl.className = 'table table-sm table-hover align-middle mb-0';

        const thead = document.createElement('thead');
        thead.className = 'table-light';
        const hdr = document.createElement('tr');
        ['#', 'Dịch vụ / Khoản mục', 'Loại', 'SL', 'Đơn giá', 'Thành tiền', 'Thời gian'].forEach(function (h, i) {
            const th = document.createElement('th');
            if (i === 0) th.style.width = '36px';
            if (i >= 3 && i <= 5) th.className = 'text-end';
            th.textContent = h;
            hdr.appendChild(th);
        });
        thead.appendChild(hdr);
        tbl.appendChild(thead);

        const tbody = document.createElement('tbody');
        rows.forEach(function (r, idx) {
            const tr = document.createElement('tr');
            tr.appendChild(createCell(String(idx + 1), 'text-muted'));

            const tdName = document.createElement('td');
            const title = document.createElement('div');
            title.className = 'fw-semibold text-dark';
            title.textContent = r.dienGiai || r.tenDichVu || '---';
            tdName.appendChild(title);
            if (r.lyDoDieuChinh) {
                const note = document.createElement('div');
                note.className = 'small text-muted';
                note.textContent = r.lyDoDieuChinh;
                tdName.appendChild(note);
            }
            tr.appendChild(tdName);

            const tdType = document.createElement('td');
            const badge = document.createElement('span');
            badge.className = 'badge bg-light text-secondary border';
            badge.textContent = r.loaiDongText || '';
            tdType.appendChild(badge);
            tr.appendChild(tdType);

            const slText = Number(r.soLuong || 0) + (r.donViTinh ? (' ' + r.donViTinh) : '');
            tr.appendChild(createCell(slText, 'text-end text-nowrap'));
            tr.appendChild(createCell(fmtMoney(r.donGia), 'text-end text-nowrap'));
            tr.appendChild(createCell(fmtMoney(r.thanhTien), 'text-end fw-bold text-primary text-nowrap'));
            tr.appendChild(createCell(r.thoiGianText || '---', 'small text-muted text-nowrap'));
            tbody.appendChild(tr);
        });
        tbl.appendChild(tbody);

        const tfoot = document.createElement('tfoot');
        tfoot.className = 'table-light';
        const ftr = document.createElement('tr');
        const flbl = document.createElement('td');
        flbl.colSpan = 5;
        flbl.className = 'text-end fw-bold';
        flbl.textContent = mode === 'services' ? 'Tổng dịch vụ & phụ thu:' : 'Tổng phát sinh:';
        const fval = document.createElement('td');
        fval.className = 'text-end fw-bold text-primary text-nowrap';
        fval.textContent = fmtMoney(totalAmount);
        const fempty = document.createElement('td');
        ftr.appendChild(flbl);
        ftr.appendChild(fval);
        ftr.appendChild(fempty);
        tfoot.appendChild(ftr);
        tbl.appendChild(tfoot);

        wrap.appendChild(tbl);
        psdServicesPane.appendChild(wrap);
    }

    function renderStayModalView() {
        if (!currentStayData) return;
        const mode = psdSectionSelect ? psdSectionSelect.value : 'guests';
        const showGuests = mode === 'guests';

        if (psdGuestSelectWrap) psdGuestSelectWrap.classList.toggle('d-none', !showGuests);
        if (psdGuestsPane) psdGuestsPane.classList.toggle('d-none', !showGuests);
        if (psdServicesPane) psdServicesPane.classList.toggle('d-none', showGuests);

        if (showGuests) {
            renderGuestsPane(currentStayData.guests || [], psdGuestSelect ? psdGuestSelect.value : 'all');
        } else {
            renderServicesPane(currentStayData.items || [], mode);
        }
    }

    if (psdSectionSelect) {
        psdSectionSelect.addEventListener('change', renderStayModalView);
    }
    if (psdGuestSelect) {
        psdGuestSelect.addEventListener('change', renderStayModalView);
    }

    document.querySelectorAll('.js-open-stay-detail').forEach(function (card) {
        card.addEventListener('click', async function (e) {
            if (e.target && e.target.closest('a, button, input, select, label')) {
                return;
            }
            const luuTruId = card.dataset.luutruid || '';
            const baseUrl = card.dataset.staydetailurl || '/Phong/StayDetail';
            if (!luuTruId || !psdModal) return;

            currentStayData = null;
            hideError(psdError);
            if (psdContent) psdContent.classList.add('d-none');
            if (psdLoading) psdLoading.classList.remove('d-none');
            if (psdFolioLink) psdFolioLink.classList.add('d-none');
            setText('psdRoomTitle', 'Đang tải...');
            setText('psdRoomMeta', '');
            psdModal.show();

            try {
                const res = await fetch(baseUrl + '?luuTruId=' + encodeURIComponent(luuTruId), {
                    method: 'GET',
                    headers: { 'X-Requested-With': 'XMLHttpRequest' }
                });
                const payload = await res.json().catch(function () { return null; });
                if (!res.ok || !payload || !payload.success || !payload.data) {
                    showError(psdError, (payload && payload.message) ? payload.message : 'Không thể tải chi tiết phòng.');
                    return;
                }

                currentStayData = payload.data;
                const s = currentStayData.stay || {};
                const guests = currentStayData.guests || [];
                const items = currentStayData.items || [];
                const serviceCount = items.filter(function (x) { return !!x.isService; }).length;

                setText('psdRoomTitle', s.roomLabel || 'Phòng');
                setText('psdRoomMeta', (s.soNguoiO || guests.length) + ' khách • ' + (s.hinhThucText || '') + ' • Nhận ' + (s.gioNhanText || '---'));

                if (psdSectionSelect) {
                    const gOpt = psdSectionSelect.querySelector('option[value="guests"]');
                    const sOpt = psdSectionSelect.querySelector('option[value="services"]');
                    if (gOpt) gOpt.textContent = 'Thông tin khách hàng trong phòng (' + guests.length + ')';
                    if (sOpt) sOpt.textContent = 'Dịch vụ đã sử dụng (' + serviceCount + ')';
                    psdSectionSelect.value = 'guests';
                }

                if (psdGuestSelect) {
                    psdGuestSelect.innerHTML = '';
                    const allOpt = document.createElement('option');
                    allOpt.value = 'all';
                    allOpt.textContent = 'Tất cả khách trong phòng (' + guests.length + ')';
                    psdGuestSelect.appendChild(allOpt);
                    guests.forEach(function (g, idx) {
                        const opt = document.createElement('option');
                        opt.value = String(g.khachHangId || '');
                        opt.textContent = (idx + 1) + '. ' + (g.hoTen || '---') + (g.laKhachChinh ? ' (Đại diện)' : '');
                        psdGuestSelect.appendChild(opt);
                    });
                    psdGuestSelect.value = 'all';
                }

                if (psdStaySummary) {
                    psdStaySummary.innerHTML = '';
                    addSummaryRow(psdStaySummary, 'Hình thức thuê', s.hinhThucText);
                    addSummaryRow(psdStaySummary, 'Giờ nhận phòng', s.gioNhanText);
                    addSummaryRow(psdStaySummary, 'Dự kiến trả', s.gioTraDuKienText);
                    addSummaryRow(psdStaySummary, 'Thời gian đã ở', (s.thoiGianDaO || '---') + ' (Tính ' + (s.soLuongTinhTien || 1) + ' ' + (s.donViText || 'ngày') + ')');
                    if (s.isOvertime) addSummaryRow(psdStaySummary, 'Quá dự kiến', s.quaGioText || 'Có', 'text-danger');
                    addSummaryRow(psdStaySummary, 'Xuất hóa đơn', s.coXuatHoaDon ? 'Có xuất HĐ' : 'Không');
                    addSummaryRow(psdStaySummary, 'Tổng chi phí', fmtMoney(s.tongChiPhi), 'text-primary');
                    addSummaryRow(psdStaySummary, 'Đã thanh toán', fmtMoney(s.tongDaThu), 'text-success');
                    addSummaryRow(psdStaySummary, 'Còn lại', fmtMoney(s.conNo), Number(s.conNo || 0) > 0 ? 'text-danger' : 'text-success');
                    if (s.ghiChu) addSummaryRow(psdStaySummary, 'Ghi chú ở', s.ghiChu);
                }

                if (psdFolioLink && (s.phieuTinhTienUrl || s.folioUrl)) {
                    psdFolioLink.href = s.phieuTinhTienUrl || s.folioUrl;
                    psdFolioLink.classList.remove('d-none');
                }

                renderStayModalView();
                if (psdContent) psdContent.classList.remove('d-none');
            } catch {
                showError(psdError, 'Lỗi kết nối khi tải chi tiết lưu trú.');
            } finally {
                if (psdLoading) psdLoading.classList.add('d-none');
            }
        });
    });

    (function initStayTimers() {
        const timerEls = Array.from(document.querySelectorAll('.js-stay-timer'));
        if (timerEls.length === 0) return;

        function parseLocalIso(str) {
            if (!str) return null;
            const m = /^(\d{4})-(\d{2})-(\d{2})T(\d{2}):(\d{2}):(\d{2})/.exec(String(str));
            if (!m) return null;
            return new Date(Number(m[1]), Number(m[2]) - 1, Number(m[3]), Number(m[4]), Number(m[5]), Number(m[6]), 0);
        }

        function pad2(n) {
            return String(n).padStart(2, '0');
        }

        function formatClock(totalSec) {
            const sec = Math.max(0, totalSec);
            const days = Math.floor(sec / 86400);
            const hrs = Math.floor((sec % 86400) / 3600);
            const mins = Math.floor((sec % 3600) / 60);
            const s = sec % 60;
            const hms = pad2(hrs) + ':' + pad2(mins) + ':' + pad2(s);
            return days > 0 ? (days + ' ngày ' + hms) : hms;
        }

        function computeBusinessNights(start, end) {
            const toBizDay = function (d) {
                const base = new Date(d.getFullYear(), d.getMonth(), d.getDate());
                if (d.getHours() < 6) base.setDate(base.getDate() - 1);
                return base;
            };
            const diffDays = Math.round((toBizDay(end) - toBizDay(start)) / 86400000);
            return Math.max(1, diffDays);
        }

        function updateAllTimers() {
            const now = new Date();
            timerEls.forEach(function (el) {
                const start = parseLocalIso(el.dataset.gionhan);
                if (!start) return;
                const expectedEnd = parseLocalIso(el.dataset.giotra);
                const ht = el.dataset.hinhthuc || '3';

                const elapsedSec = Math.max(0, Math.floor((now.getTime() - start.getTime()) / 1000));
                const clockEl = el.querySelector('.js-stay-clock');
                const unitEl = el.querySelector('.js-stay-unit');

                if (clockEl) {
                    clockEl.textContent = formatClock(elapsedSec);
                }

                const isOvertime = !!(expectedEnd && now.getTime() > expectedEnd.getTime());
                el.classList.toggle('is-hourly', ht === '1' && !isOvertime);
                el.classList.toggle('is-overtime', isOvertime);

                let unitText = '';
                if (ht === '1') {
                    const hours = Math.max(1, Math.ceil(elapsedSec / 3600));
                    unitText = 'Tính ' + hours + ' giờ' + (isOvertime ? ' • Quá giờ' : '');
                } else if (ht === '2') {
                    const nights = computeBusinessNights(start, now);
                    unitText = 'Tính ' + nights + ' đêm' + (isOvertime ? ' • Quá giờ' : '');
                } else {
                    const days = Math.max(1, Math.ceil(elapsedSec / 86400));
                    unitText = 'Tính ' + days + ' ngày' + (isOvertime ? ' • Quá giờ' : '');
                }

                if (unitEl) {
                    unitEl.textContent = unitText;
                }
            });
        }

        updateAllTimers();
        window.setInterval(updateAllTimers, 1000);
    })();
})();
