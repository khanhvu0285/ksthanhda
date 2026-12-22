// @ts-nocheck
(function () {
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

    function ensureErrorBox(form, id) {
        let box = document.getElementById(id);
        if (!box && form) {
            box = document.createElement('div');
            box.id = id;
            box.className = 'alert alert-danger d-none py-2 small mb-2';
            const body = form.querySelector('.modal-body') || form;
            body.prepend(box);
        }
        return box;
    }

    function setImageSlot(imgId, emptyId, hasImage, url) {
        const imgEl = document.getElementById(imgId);
        const emptyEl = document.getElementById(emptyId);
        if (!imgEl || !emptyEl) return;

        if (hasImage) {
            imgEl.src = url;
            imgEl.classList.remove('d-none');
            emptyEl.classList.add('d-none');
        } else {
            imgEl.removeAttribute('src');
            imgEl.classList.add('d-none');
            emptyEl.classList.remove('d-none');
        }
    }

    let rows = [];
    let activeIndex = -1;

    function refreshRows() {
        const table = document.querySelector('.kh-table');
        rows = table ? Array.prototype.slice.call(table.querySelectorAll('tbody tr[data-kh-id]')) : [];
        if (activeIndex > rows.length - 1) activeIndex = rows.length - 1;
    }

    function setActive(index) {
        if (!rows.length) return;
        if (index < 0) index = 0;
        if (index > rows.length - 1) index = rows.length - 1;
        rows.forEach(function (r) { r.classList.remove('kh-row-active'); });
        activeIndex = index;
        const row = rows[index];
        row.classList.add('kh-row-active');
        if (row.scrollIntoView) row.scrollIntoView({ block: 'nearest' });
    }

    function clearActive() {
        rows.forEach(function (r) { r.classList.remove('kh-row-active'); });
        activeIndex = -1;
    }

    function activeRow() {
        return activeIndex >= 0 && activeIndex < rows.length ? rows[activeIndex] : null;
    }

    function init() {
        const filterForm = document.getElementById('khachHangFilterForm');
        if (filterForm) {
            filterForm.querySelectorAll('select').forEach(function (selectEl) {
                selectEl.addEventListener('change', function () {
                    filterForm.requestSubmit();
                });
            });
        }

        const bs = window.bootstrap;
        if (!bs || !bs.Modal) return;

        const cccdModalEl = document.getElementById('viewCccdModal');
        const createModalEl = document.getElementById('createKhachHangModal');
        const createForm = document.getElementById('createKhachHangForm');

        const editModalEl = document.getElementById('editKhachHangModal');
        const editForm = document.getElementById('editKhachHangForm');
        const editError = document.getElementById('editKhachHangError');
        const editSubmitBtn = document.getElementById('editKhachHangSubmitBtn');

        const deleteModalEl = document.getElementById('deleteKhachHangModal');
        const deleteForm = document.getElementById('deleteKhachHangForm');
        const deleteError = document.getElementById('deleteKhachHangError');
        const deleteSubmitBtn = document.getElementById('deleteKhachHangSubmitBtn');

        const cccdModal = cccdModalEl ? bs.Modal.getOrCreateInstance(cccdModalEl) : null;
        const createModal = createModalEl ? bs.Modal.getOrCreateInstance(createModalEl) : null;
        const editModal = editModalEl ? bs.Modal.getOrCreateInstance(editModalEl) : null;
        const deleteModal = deleteModalEl ? bs.Modal.getOrCreateInstance(deleteModalEl) : null;

        if (createModalEl) {
            createModalEl.addEventListener('shown.bs.modal', function () {
                const first = createModalEl.querySelector('input:not([type="hidden"]), textarea, select');
                if (first) first.focus();
            });
        }

        document.querySelectorAll('.js-open-cccd-modal').forEach(function (btn) {
            btn.addEventListener('click', function () {
                const id = btn.dataset.id || '';
                const baseUrl = btn.dataset.imgurl || '/KhachHang/AnhCccd';
                const hasFront = btn.dataset.front === 'true';
                const hasBack = btn.dataset.back === 'true';
                const bust = Date.now();

                setText('cccdKhachHangName', btn.dataset.ten);
                setImageSlot('cccdFrontPreview', 'cccdFrontEmpty', hasFront, baseUrl + '?khachHangId=' + encodeURIComponent(id) + '&matTruoc=true&t=' + bust);
                setImageSlot('cccdBackPreview', 'cccdBackEmpty', hasBack, baseUrl + '?khachHangId=' + encodeURIComponent(id) + '&matTruoc=false&t=' + bust);
                if (cccdModal) cccdModal.show();
            });
        });

        document.querySelectorAll('.js-open-edit-khachhang').forEach(function (btn) {
            btn.addEventListener('click', function () {
                hideError(editError);
                setValue('editKhachHangId', btn.dataset.id);
                setValue('editHoTen', btn.dataset.ten);
                setValue('editNgaySinh', btn.dataset.ngaysinh || '');
                setValue('editSoDienThoai', btn.dataset.sdt);
                setValue('editSoGiayTo', btn.dataset.sogiayto);
                setValue('editGioiTinh', btn.dataset.gioitinh || '1');
                setValue('editQuocTich', btn.dataset.quoctich || 'Việt Nam');
                setValue('editDiaChi', btn.dataset.diachi);
                setValue('editKhachHangTrangThai', btn.dataset.trangthai || '1');
                setValue('editKhachHangGhiChu', btn.dataset.ghichu);
                setValue('editFileCccdMatTruoc', '');
                setValue('editFileCccdMatSau', '');
                setText('editFrontStatus', btn.dataset.front === 'true' ? '(đã có)' : '(chưa có)');
                setText('editBackStatus', btn.dataset.back === 'true' ? '(đã có)' : '(chưa có)');
                if (editModal) editModal.show();
            });
        });

        document.querySelectorAll('.js-open-delete-khachhang').forEach(function (btn) {
            btn.addEventListener('click', function () {
                hideError(deleteError);
                setValue('deleteKhachHangId', btn.dataset.id);
                setText('deleteKhachHangName', btn.dataset.ten);
                if (deleteModal) deleteModal.show();
            });
        });

        if (createForm) {
            const createError = ensureErrorBox(createForm, 'createKhachHangError');
            createForm.addEventListener('submit', async function (e) {
                e.preventDefault();
                hideError(createError);
                if (window.jQuery && typeof window.jQuery(createForm).valid === 'function' && !window.jQuery(createForm).valid()) {
                    return;
                }
                const submitBtn = createForm.querySelector('button[type="submit"]');
                if (submitBtn) submitBtn.disabled = true;
                try {
                    const res = await window.HotelApi.post('/api/khachhang', window.HotelApi.buildFormData(createForm, 'CreateForm'));
                    if (!res.success) {
                        showError(createError, res.message || 'Không thể thêm khách hàng.');
                        return;
                    }
                    if (createModal) createModal.hide();
                    if (window.HotelToast) window.HotelToast.show(res.message || 'Thêm mới khách hàng thành công.', 'success');
                    await window.HotelApi.syncContent();
                } finally {
                    if (submitBtn) submitBtn.disabled = false;
                }
            });
        }

        if (editForm) {
            editForm.addEventListener('submit', async function (e) {
                e.preventDefault();
                hideError(editError);
                const id = (document.getElementById('editKhachHangId') || {}).value || '';
                if (editSubmitBtn) editSubmitBtn.disabled = true;
                try {
                    const res = await window.HotelApi.put('/api/khachhang/' + encodeURIComponent(id), window.HotelApi.buildFormData(editForm));
                    if (!res.success) {
                        showError(editError, res.message || 'Không thể cập nhật khách hàng.');
                        return;
                    }
                    if (editModal) editModal.hide();
                    if (window.HotelToast) window.HotelToast.show(res.message || 'Cập nhật khách hàng thành công.', 'success');
                    await window.HotelApi.syncContent();
                } finally {
                    if (editSubmitBtn) editSubmitBtn.disabled = false;
                }
            });
        }

        if (deleteForm) {
            deleteForm.addEventListener('submit', async function (e) {
                e.preventDefault();
                hideError(deleteError);
                const id = (document.getElementById('deleteKhachHangId') || {}).value || '';
                if (deleteSubmitBtn) deleteSubmitBtn.disabled = true;
                try {
                    const res = await window.HotelApi.delete('/api/khachhang/' + encodeURIComponent(id));
                    if (!res.success) {
                        showError(deleteError, res.message || 'Không thể xóa khách hàng.');
                        return;
                    }
                    if (deleteModal) deleteModal.hide();
                    if (window.HotelToast) window.HotelToast.show(res.message || 'Xóa khách hàng thành công.', 'success');
                    await window.HotelApi.syncContent();
                } finally {
                    if (deleteSubmitBtn) deleteSubmitBtn.disabled = false;
                }
            });
        }

        if (window.HotelCccdQr) {
            if (createForm) {
                const createQrOpts = {
                    scanBtnEl: document.getElementById('khCreateQrScanBtn'),
                    quickInputEl: document.getElementById('khCreateQrQuickInput'),
                    hoTenEl: createForm.querySelector('[name="CreateForm.HoTen"]'),
                    ngaySinhEl: createForm.querySelector('[name="CreateForm.NgaySinh"]'),
                    gioiTinhEl: createForm.querySelector('[name="CreateForm.GioiTinh"]'),
                    soGiayToEl: createForm.querySelector('[name="CreateForm.SoGiayTo"]'),
                    quocTichEl: createForm.querySelector('[name="CreateForm.QuocTich"]'),
                    diaChiEl: createForm.querySelector('[name="CreateForm.DiaChi"]'),
                    ghiChuEl: createForm.querySelector('[name="CreateForm.GhiChu"]'),
                    fileTruocEl: createForm.querySelector('[name="CreateForm.FileCccdMatTruoc"]')
                };
                window.HotelCccdQr.bindGuestForm(createQrOpts);

                const toolbarScanBtn = document.getElementById('khToolbarQrScanBtn');
                if (toolbarScanBtn) {
                    toolbarScanBtn.addEventListener('click', function () {
                        window.HotelCccdQr.openScanner(function (parsed) {
                            createForm.reset();
                            window.HotelCccdQr.applyToForm(createQrOpts, parsed);
                            if (createModal) {
                                setTimeout(function () { createModal.show(); }, 200);
                            }
                        });
                    });
                }
            }

            if (editForm) {
                window.HotelCccdQr.bindGuestForm({
                    scanBtnEl: document.getElementById('khEditQrScanBtn'),
                    hoTenEl: document.getElementById('editHoTen'),
                    ngaySinhEl: document.getElementById('editNgaySinh'),
                    gioiTinhEl: document.getElementById('editGioiTinh'),
                    soGiayToEl: document.getElementById('editSoGiayTo'),
                    quocTichEl: document.getElementById('editQuocTich'),
                    diaChiEl: document.getElementById('editDiaChi'),
                    ghiChuEl: document.getElementById('editKhachHangGhiChu'),
                    fileTruocEl: document.getElementById('editFileCccdMatTruoc')
                });
            }
        }

        const table = document.querySelector('.kh-table');
        if (table) {
            table.addEventListener('click', function (e) {
                if (e.target.closest('button, a, input, select, label')) return;
                const tr = e.target.closest('tr[data-kh-id]');
                if (!tr) return;
                refreshRows();
                setActive(rows.indexOf(tr));
            });

            table.addEventListener('dblclick', function (e) {
                if (e.target.closest('button, a, input, select, label')) return;
                const tr = e.target.closest('tr[data-kh-id]');
                if (!tr) return;
                const editBtn = tr.querySelector('.js-open-edit-khachhang');
                if (editBtn) editBtn.click();
            });
        }

        activeIndex = -1;
        refreshRows();
    }

    function isTyping(el) {
        if (!el) return false;
        const tag = (el.tagName || '').toLowerCase();
        return tag === 'input' || tag === 'textarea' || tag === 'select' || el.isContentEditable === true;
    }

    function modalOpen() {
        return !!document.querySelector('.modal.show');
    }

    document.addEventListener('keydown', function (e) {
        if (!document.querySelector('.kh-table')) return;
        const key = e.key;
        const bs = window.bootstrap;
        const createModalEl = document.getElementById('createKhachHangModal');
        const searchInput = document.querySelector('.kh-search input[name="tuKhoa"]');
        const hasDelete = !!document.getElementById('deleteKhachHangModal');

        if ((e.ctrlKey || e.metaKey) && key === 'Enter') {
            const openModal = document.querySelector('.modal.show');
            if (openModal) {
                e.preventDefault();
                const form = openModal.querySelector('form');
                if (form && typeof form.requestSubmit === 'function') form.requestSubmit();
            }
            return;
        }

        if (key === 'F2') {
            e.preventDefault();
            if (!modalOpen() && createModalEl && bs && bs.Modal) {
                bs.Modal.getOrCreateInstance(createModalEl).show();
            }
            return;
        }

        if (key === 'F3') {
            e.preventDefault();
            if (searchInput) {
                searchInput.focus();
                searchInput.select();
            }
            return;
        }

        if (key === 'Escape' && e.target === searchInput) {
            searchInput.blur();
            return;
        }

        if (modalOpen() || isTyping(e.target)) return;
        if (e.target.closest && e.target.closest('button, a') && key !== 'Escape') return;

        refreshRows();

        if (key === 'ArrowDown') {
            e.preventDefault();
            setActive(activeIndex + 1);
        } else if (key === 'ArrowUp') {
            e.preventDefault();
            setActive(activeIndex <= 0 ? 0 : activeIndex - 1);
        } else if (key === 'Escape') {
            clearActive();
        } else if (key === 'Enter') {
            const row = activeRow();
            if (!row) return;
            e.preventDefault();
            const editBtn = row.querySelector('.js-open-edit-khachhang');
            if (editBtn) editBtn.click();
        } else if (key === 'Delete' && hasDelete) {
            const row = activeRow();
            if (!row) return;
            e.preventDefault();
            const delBtn = row.querySelector('.js-open-delete-khachhang');
            if (delBtn) delBtn.click();
        }
    });

    init();
    document.addEventListener('hotel:content-synced', init);
})();
