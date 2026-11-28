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
})();
