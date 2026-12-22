// @ts-nocheck
(function () {
    const workspace = document.getElementById('loaiPhongWorkspace');
    const apiBase = (workspace && workspace.dataset.apiBase) || '/api/loaiphong';
    let canManage = workspace ? workspace.dataset.canManage === 'true' : false;

    const reduceMotion = window.matchMedia
        && window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    function countUp(el) {
        const target = parseInt(el.getAttribute('data-lp-count') || '', 10);
        if (!Number.isFinite(target) || target <= 0 || reduceMotion) return;

        const duration = 700;
        const start = performance.now();
        el.textContent = '0';

        function tick(now) {
            const progress = Math.min((now - start) / duration, 1);
            const eased = 1 - Math.pow(1 - progress, 3);
            el.textContent = Math.round(target * eased).toLocaleString('vi-VN');
            if (progress < 1) requestAnimationFrame(tick);
        }

        requestAnimationFrame(tick);
    }

    document.querySelectorAll('[data-lp-count]').forEach(countUp);

    const tablePanel = document.getElementById('loaiPhongTablePanel');
    const tableBody = document.getElementById('loaiPhongTableBody');
    const countBadge = document.getElementById('lpCountBadge');
    const statTotalEl = document.getElementById('lpStatTotal');
    const statActiveEl = document.getElementById('lpStatActive');
    const statMinPriceEl = document.getElementById('lpStatMinPrice');

    const filterForm = document.getElementById('loaiPhongFilterForm');
    const searchInput = document.getElementById('lpSearchInput');
    const statusSelect = document.getElementById('lpTrangThaiSelect');
    const resetFilterBtn = document.getElementById('lpResetFilterBtn');

    const createForm = document.getElementById('createLoaiPhongForm');
    const createError = document.getElementById('createLoaiPhongError');
    const createSubmitBtn = document.getElementById('createLoaiPhongSubmitBtn');

    const bs = window.bootstrap;
    const editModalEl = document.getElementById('editLoaiPhongModal');
    const editForm = document.getElementById('editLoaiPhongForm');
    const editError = document.getElementById('editLoaiPhongError');
    const editSubmitBtn = document.getElementById('editLoaiPhongSubmitBtn');

    const deleteModalEl = document.getElementById('deleteLoaiPhongModal');
    const deleteForm = document.getElementById('deleteLoaiPhongForm');
    const deleteError = document.getElementById('deleteLoaiPhongError');
    const deleteSubmitBtn = document.getElementById('deleteLoaiPhongSubmitBtn');

    const editModal = bs && bs.Modal && editModalEl ? bs.Modal.getOrCreateInstance(editModalEl) : null;
    const deleteModal = bs && bs.Modal && deleteModalEl ? bs.Modal.getOrCreateInstance(deleteModalEl) : null;

    let activeFetchController = null;

    function escapeHtml(value) {
        return String(value ?? '')
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#39;');
    }

    function formatMoney(value) {
        const num = Number(value || 0);
        if (!Number.isFinite(num)) return '0';
        return Math.round(num).toLocaleString('en-US');
    }

    function toNumber(value, fallback) {
        const num = Number(value);
        return Number.isFinite(num) ? num : fallback;
    }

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

    function notifySuccess(message) {
        if (window.HotelToast && typeof window.HotelToast.show === 'function') {
            window.HotelToast.show(message, 'success');
        }
    }

    function notifyError(message) {
        if (window.HotelToast && typeof window.HotelToast.show === 'function') {
            window.HotelToast.show(message, 'error');
        }
    }

    function getFilterState() {
        const tuKhoa = searchInput ? searchInput.value.trim() : '';
        const trangThaiRaw = statusSelect ? statusSelect.value : '';
        const trangThaiFilter = trangThaiRaw === '' ? null : parseInt(trangThaiRaw, 10);
        return {
            tuKhoa: tuKhoa,
            trangThaiFilter: Number.isFinite(trangThaiFilter) ? trangThaiFilter : null
        };
    }

    function syncBrowserUrl(tuKhoa, trangThaiFilter) {
        if (!window.history || typeof window.history.replaceState !== 'function') return;
        const params = new URLSearchParams();
        if (tuKhoa) params.set('tuKhoa', tuKhoa);
        if (trangThaiFilter !== null && trangThaiFilter !== undefined && trangThaiFilter !== '') {
            params.set('trangThaiFilter', String(trangThaiFilter));
        }
        const qs = params.toString();
        const nextUrl = window.location.pathname + (qs ? '?' + qs : '');
        window.history.replaceState(null, '', nextUrl);
    }

    function disposeTableTooltips() {
        if (!tableBody || !bs || !bs.Tooltip) return;
        tableBody.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(function (el) {
            const inst = bs.Tooltip.getInstance(el);
            if (inst) inst.dispose();
        });
    }

    function renderEmptyRow() {
        const colspan = canManage ? 11 : 10;
        return (
            '<tr>' +
                '<td colspan="' + colspan + '">' +
                    '<div class="lp-empty">' +
                        '<span class="lp-empty-icon" aria-hidden="true">' +
                            '<svg viewBox="0 0 24 24">' +
                                '<circle cx="11" cy="11" r="7" />' +
                                '<path d="m20 20-3.2-3.2" />' +
                            '</svg>' +
                        '</span>' +
                        '<div class="lp-empty-title">Không tìm thấy loại phòng</div>' +
                        '<div class="lp-empty-sub">Thử đổi từ khóa hoặc bỏ bộ lọc trạng thái để xem toàn bộ danh mục.</div>' +
                    '</div>' +
                '</td>' +
            '</tr>'
        );
    }

    function renderRow(item, index) {
        const stt = index + 1;
        const active = item.trangThai === 1;
        const descHtml = item.moTa
            ? '<span class="lp-name-desc" title="' + escapeHtml(item.moTa) + '">' + escapeHtml(item.moTa) + '</span>'
            : '';
        const statusHtml = active
            ? '<span class="lp-status is-active">Hoạt động</span>'
            : '<span class="lp-status is-off">Ngưng</span>';

        const actionsHtml = canManage
            ? (
                '<td class="text-center">' +
                    '<div class="pms-act-group">' +
                        '<button type="button" ' +
                            'class="pms-act-btn pms-act-btn--primary js-open-edit-loaiphong" ' +
                            'data-bs-toggle="tooltip" data-bs-placement="top" ' +
                            'title="Sửa loại phòng" aria-label="Sửa loại phòng" ' +
                            'data-id="' + escapeHtml(item.loaiPhongId) + '" ' +
                            'data-ten="' + escapeHtml(item.tenLoaiPhong) + '" ' +
                            'data-giagio="' + escapeHtml(item.giaGio ?? 0) + '" ' +
                            'data-giaquadem="' + escapeHtml(item.giaQuaDem ?? 0) + '" ' +
                            'data-giangay="' + escapeHtml(item.giaNgay ?? 0) + '" ' +
                            'data-giaphuthu="' + escapeHtml(item.giaPhuThuQuaGio ?? 0) + '" ' +
                            'data-gia1phan3="' + escapeHtml(item.gia1Phan3QuaDem ?? 0) + '" ' +
                            'data-gia1phan2="' + escapeHtml(item.gia1Phan2QuaDem ?? 0) + '" ' +
                            'data-sokhach="' + escapeHtml(item.soKhachToiDa ?? 2) + '" ' +
                            'data-mota="' + escapeHtml(item.moTa ?? '') + '" ' +
                            'data-trangthai="' + escapeHtml(item.trangThai ?? 1) + '">' +
                            '<svg viewBox="0 0 24 24" aria-hidden="true">' +
                                '<path d="M4 20h4L19 9a2.1 2.1 0 0 0-3-3L5 17v3Z" />' +
                            '</svg>' +
                        '</button>' +
                        '<button type="button" ' +
                            'class="pms-act-btn pms-act-btn--danger js-open-delete-loaiphong" ' +
                            'data-bs-toggle="tooltip" data-bs-placement="top" ' +
                            'title="Xóa loại phòng" aria-label="Xóa loại phòng" ' +
                            'data-id="' + escapeHtml(item.loaiPhongId) + '" ' +
                            'data-ten="' + escapeHtml(item.tenLoaiPhong) + '">' +
                            '<svg viewBox="0 0 24 24" aria-hidden="true">' +
                                '<path d="M4 7h16M9 7V5.5A1.5 1.5 0 0 1 10.5 4h3A1.5 1.5 0 0 1 15 5.5V7" />' +
                                '<path d="M6.5 7l.9 12.1A1.9 1.9 0 0 0 9.3 21h5.4a1.9 1.9 0 0 0 1.9-1.9L17.5 7" />' +
                                '<path d="M10 11v6M14 11v6" />' +
                            '</svg>' +
                        '</button>' +
                    '</div>' +
                '</td>'
            )
            : '';

        return (
            '<tr class="lp-row" style="--lp-i: ' + stt + ';">' +
                '<td><span class="lp-stt">' + stt + '</span></td>' +
                '<td><div class="lp-name"><span class="lp-name-text">' + escapeHtml(item.tenLoaiPhong) + '</span>' + descHtml + '</div></td>' +
                '<td class="text-end lp-money">' + formatMoney(item.giaGio) + '<span class="lp-unit">đ</span></td>' +
                '<td class="text-end lp-money">' + formatMoney(item.giaQuaDem) + '<span class="lp-unit">đ</span></td>' +
                '<td class="text-end lp-money lp-money-main">' + formatMoney(item.giaNgay) + '<span class="lp-unit">đ</span></td>' +
                '<td class="text-end lp-money lp-money-muted">' + formatMoney(item.giaPhuThuQuaGio) + '<span class="lp-unit">đ</span></td>' +
                '<td class="text-end lp-money lp-money-muted">' + formatMoney(item.gia1Phan3QuaDem) + '<span class="lp-unit">đ</span></td>' +
                '<td class="text-end lp-money lp-money-muted">' + formatMoney(item.gia1Phan2QuaDem) + '<span class="lp-unit">đ</span></td>' +
                '<td class="text-center">' +
                    '<span class="lp-guests">' +
                        '<svg viewBox="0 0 24 24" aria-hidden="true">' +
                            '<circle cx="12" cy="8" r="3.2" />' +
                            '<path d="M5.5 20a6.5 6.5 0 0 1 13 0" />' +
                        '</svg>' +
                        escapeHtml(item.soKhachToiDa ?? 2) +
                    '</span>' +
                '</td>' +
                '<td>' + statusHtml + '</td>' +
                actionsHtml +
            '</tr>'
        );
    }

    function renderWorkspace(data, resetPage) {
        if (!data) return;

        const items = Array.isArray(data.items) ? data.items : [];
        if (typeof data.coQuyenQuanTri === 'boolean') {
            canManage = data.coQuyenQuanTri;
        }

        const statusCounts = data.statusCounts || {};
        const totalAll = (data.totalAllCount && data.totalAllCount > 0) ? data.totalAllCount : items.length;
        const activeCount = statusCounts['1'] !== undefined
            ? statusCounts['1']
            : (statusCounts[1] !== undefined ? statusCounts[1] : items.filter(function (x) { return x.trangThai === 1; }).length);
        const inactiveCount = statusCounts['0'] !== undefined
            ? statusCounts['0']
            : (statusCounts[0] !== undefined ? statusCounts[0] : items.filter(function (x) { return x.trangThai === 0; }).length);

        const positiveDayPrices = items
            .map(function (x) { return Number(x.giaNgay || 0); })
            .filter(function (p) { return p > 0; });
        const minDayPrice = positiveDayPrices.length > 0 ? Math.min.apply(null, positiveDayPrices) : 0;

        if (statTotalEl) statTotalEl.textContent = totalAll.toLocaleString('vi-VN');
        if (statActiveEl) statActiveEl.textContent = activeCount.toLocaleString('vi-VN');
        if (statMinPriceEl) statMinPriceEl.innerHTML = formatMoney(minDayPrice) + '<small>đ</small>';

        if (countBadge) {
            countBadge.textContent = canManage ? (items.length + ' mục') : 'Chế độ xem · Lễ tân';
        }

        const currentFilter = (data.trangThaiFilter === null || data.trangThaiFilter === undefined)
            ? ''
            : String(data.trangThaiFilter);

        if (statusSelect) {
            const optAll = statusSelect.querySelector('option[value=""]');
            const optActive = statusSelect.querySelector('option[value="1"]');
            const optInactive = statusSelect.querySelector('option[value="0"]');
            if (optAll) optAll.textContent = 'Tất cả (' + totalAll + ')';
            if (optActive) optActive.textContent = 'Hoạt động (' + activeCount + ')';
            if (optInactive) optInactive.textContent = 'Ngưng (' + inactiveCount + ')';
            statusSelect.value = currentFilter;
        }

        document.querySelectorAll('[data-lp-chip-status]').forEach(function (chip) {
            const chipStatus = chip.getAttribute('data-lp-chip-status') || '';
            chip.classList.toggle('is-active', chipStatus === currentFilter);
        });

        const badgeAll = document.querySelector('[data-lp-chip-count=""]');
        const badgeActive = document.querySelector('[data-lp-chip-count="1"]');
        const badgeInactive = document.querySelector('[data-lp-chip-count="0"]');
        if (badgeAll) badgeAll.textContent = String(totalAll);
        if (badgeActive) badgeActive.textContent = String(activeCount);
        if (badgeInactive) badgeInactive.textContent = String(inactiveCount);

        if (tableBody) {
            disposeTableTooltips();
            tableBody.innerHTML = items.length === 0
                ? renderEmptyRow()
                : items.map(renderRow).join('');
        }

        if (window.PmsTable && tablePanel) {
            window.PmsTable.refresh(tablePanel, !!resetPage);
        }
    }

    async function loadList(options) {
        if (!window.HotelApi) return;

        const opts = options || {};
        const state = getFilterState();
        const tuKhoa = opts.tuKhoa !== undefined ? opts.tuKhoa : state.tuKhoa;
        const trangThaiFilter = opts.trangThaiFilter !== undefined ? opts.trangThaiFilter : state.trangThaiFilter;

        if (activeFetchController) {
            activeFetchController.abort();
        }
        activeFetchController = new AbortController();

        if (tablePanel) {
            tablePanel.classList.add('is-loading');
        }

        try {
            const res = await window.HotelApi.get(
                apiBase,
                {
                    tuKhoa: tuKhoa,
                    trangThaiFilter: trangThaiFilter
                },
                { signal: activeFetchController.signal }
            );

            if (res.aborted) return;

            if (!res.success || !res.data) {
                notifyError(res.message || 'Không thể tải danh sách loại phòng.');
                return;
            }

            syncBrowserUrl(tuKhoa, trangThaiFilter);
            renderWorkspace(res.data, !!opts.resetPage);
        } finally {
            if (tablePanel) {
                tablePanel.classList.remove('is-loading');
            }
        }
    }

    function readFormPayload(form, prefix) {
        const fd = new FormData(form);
        const get = function (name) {
            return fd.get(prefix ? (prefix + '.' + name) : name);
        };

        return {
            loaiPhongId: get('LoaiPhongId') || null,
            tenLoaiPhong: String(get('TenLoaiPhong') || '').trim(),
            giaGio: toNumber(get('GiaGio'), 0),
            giaQuaDem: toNumber(get('GiaQuaDem'), 0),
            giaNgay: toNumber(get('GiaNgay'), 0),
            giaPhuThuQuaGio: toNumber(get('GiaPhuThuQuaGio'), 0),
            gia1Phan3QuaDem: toNumber(get('Gia1Phan3QuaDem'), 0),
            gia1Phan2QuaDem: toNumber(get('Gia1Phan2QuaDem'), 0),
            soKhachToiDa: toNumber(get('SoKhachToiDa'), 2),
            moTa: String(get('MoTa') || '').trim() || null,
            trangThai: toNumber(get('TrangThai'), 1)
        };
    }

    if (filterForm) {
        filterForm.addEventListener('submit', function (e) {
            e.preventDefault();
            loadList({ resetPage: true });
        });
    }

    if (statusSelect) {
        statusSelect.addEventListener('change', function () {
            loadList({ resetPage: true });
        });
    }

    if (resetFilterBtn) {
        resetFilterBtn.addEventListener('click', function (e) {
            e.preventDefault();
            if (searchInput) searchInput.value = '';
            if (statusSelect) statusSelect.value = '';
            loadList({ tuKhoa: '', trangThaiFilter: null, resetPage: true });
        });
    }

    document.querySelectorAll('[data-lp-chip-status]').forEach(function (chip) {
        chip.addEventListener('click', function (e) {
            e.preventDefault();
            const statusVal = chip.getAttribute('data-lp-chip-status') || '';
            if (statusSelect) statusSelect.value = statusVal;
            const parsed = statusVal === '' ? null : parseInt(statusVal, 10);
            loadList({ trangThaiFilter: Number.isFinite(parsed) ? parsed : null, resetPage: true });
        });
    });

    if (tableBody) {
        tableBody.addEventListener('click', function (e) {
            const editBtn = e.target.closest('.js-open-edit-loaiphong');
            if (editBtn) {
                hideError(editError);
                setValue('editLoaiPhongId', editBtn.dataset.id);
                setValue('editTenLoaiPhong', editBtn.dataset.ten);
                setValue('editGiaGio', editBtn.dataset.giagio);
                setValue('editGiaQuaDem', editBtn.dataset.giaquadem);
                setValue('editGiaNgay', editBtn.dataset.giangay);
                setValue('editGiaPhuThuQuaGio', editBtn.dataset.giaphuthu);
                setValue('editGia1Phan3QuaDem', editBtn.dataset.gia1phan3);
                setValue('editGia1Phan2QuaDem', editBtn.dataset.gia1phan2);
                setValue('editSoKhachToiDa', editBtn.dataset.sokhach);
                setValue('editMoTa', editBtn.dataset.mota);
                setValue('editTrangThai', editBtn.dataset.trangthai || '1');
                if (editModal) editModal.show();
                return;
            }

            const deleteBtn = e.target.closest('.js-open-delete-loaiphong');
            if (deleteBtn) {
                hideError(deleteError);
                setValue('deleteLoaiPhongId', deleteBtn.dataset.id);
                setText('deleteLoaiPhongName', deleteBtn.dataset.ten);
                if (deleteModal) deleteModal.show();
            }
        });
    }

    if (createForm) {
        createForm.addEventListener('submit', async function (e) {
            e.preventDefault();
            hideError(createError);

            if (window.jQuery && typeof window.jQuery(createForm).valid === 'function') {
                if (!window.jQuery(createForm).valid()) {
                    return;
                }
            }

            const payload = readFormPayload(createForm, 'CreateForm');
            if (!payload.tenLoaiPhong) {
                showError(createError, 'Vui lòng nhập tên loại phòng.');
                return;
            }

            if (createSubmitBtn) createSubmitBtn.disabled = true;
            try {
                const res = await window.HotelApi.post(apiBase, payload);
                if (!res.success) {
                    showError(createError, res.message || 'Không thể tạo loại phòng.');
                    return;
                }

                createForm.reset();
                notifySuccess(res.message || 'Tạo loại phòng thành công.');
                await loadList({ resetPage: true });
            } finally {
                if (createSubmitBtn) createSubmitBtn.disabled = false;
            }
        });

        createForm.addEventListener('reset', function () {
            hideError(createError);
        });
    }

    if (editForm) {
        editForm.addEventListener('submit', async function (e) {
            e.preventDefault();
            hideError(editError);

            const payload = readFormPayload(editForm, '');
            if (!payload.loaiPhongId) {
                showError(editError, 'Không xác định được loại phòng cần cập nhật.');
                return;
            }

            if (editSubmitBtn) editSubmitBtn.disabled = true;
            try {
                const res = await window.HotelApi.put(
                    apiBase + '/' + encodeURIComponent(payload.loaiPhongId),
                    payload
                );

                if (!res.success) {
                    showError(editError, res.message || 'Không thể cập nhật loại phòng.');
                    return;
                }

                if (editModal) editModal.hide();
                notifySuccess(res.message || 'Cập nhật loại phòng thành công.');
                await loadList({ resetPage: false });
            } finally {
                if (editSubmitBtn) editSubmitBtn.disabled = false;
            }
        });
    }

    if (deleteForm) {
        deleteForm.addEventListener('submit', async function (e) {
            e.preventDefault();
            hideError(deleteError);

            const idInput = document.getElementById('deleteLoaiPhongId');
            const id = idInput ? idInput.value.trim() : '';
            if (!id) {
                showError(deleteError, 'Mã loại phòng không hợp lệ.');
                return;
            }

            if (deleteSubmitBtn) deleteSubmitBtn.disabled = true;
            try {
                const res = await window.HotelApi.delete(apiBase + '/' + encodeURIComponent(id));
                if (!res.success) {
                    showError(deleteError, res.message || 'Không thể xóa loại phòng.');
                    return;
                }

                if (deleteModal) deleteModal.hide();
                notifySuccess(res.message || 'Đã xóa loại phòng.');
                await loadList({ resetPage: false });
            } finally {
                if (deleteSubmitBtn) deleteSubmitBtn.disabled = false;
            }
        });
    }
})();
