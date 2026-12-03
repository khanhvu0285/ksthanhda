// @ts-nocheck
(function () {
    const filterForm = document.getElementById('khachHangFilterForm');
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

    const cccdModalEl = document.getElementById('viewCccdModal');
    const editModalEl = document.getElementById('editKhachHangModal');
    const editForm = document.getElementById('editKhachHangForm');
    const editError = document.getElementById('editKhachHangError');
    const editSubmitBtn = document.getElementById('editKhachHangSubmitBtn');

    const deleteModalEl = document.getElementById('deleteKhachHangModal');
    const deleteForm = document.getElementById('deleteKhachHangForm');
    const deleteError = document.getElementById('deleteKhachHangError');
    const deleteSubmitBtn = document.getElementById('deleteKhachHangSubmitBtn');

    const cccdModal = cccdModalEl ? bs.Modal.getOrCreateInstance(cccdModalEl) : null;
    const editModal = editModalEl ? bs.Modal.getOrCreateInstance(editModalEl) : null;
    const deleteModal = deleteModalEl ? bs.Modal.getOrCreateInstance(deleteModalEl) : null;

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

    document.querySelectorAll('.js-open-cccd-modal').forEach(function (btn) {
        btn.addEventListener('click', function () {
            const id = btn.dataset.id || '';
            const baseUrl = btn.dataset.imgurl || '/KhachHang/AnhCccd';
            const hasFront = btn.dataset.front === 'true';
            const hasBack = btn.dataset.back === 'true';
            const bust = Date.now();

            setText('cccdKhachHangName', btn.dataset.ten);
            setImageSlot(
                'cccdFrontPreview',
                'cccdFrontEmpty',
                hasFront,
                baseUrl + '?khachHangId=' + encodeURIComponent(id) + '&matTruoc=true&t=' + bust
            );
            setImageSlot(
                'cccdBackPreview',
                'cccdBackEmpty',
                hasBack,
                baseUrl + '?khachHangId=' + encodeURIComponent(id) + '&matTruoc=false&t=' + bust
            );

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

    async function submitModalForm(form, errorBox, submitBtn) {
        if (!form) return;
        hideError(errorBox);
        if (submitBtn) submitBtn.disabled = true;

        try {
            const response = await fetch(form.action, {
                method: 'POST',
                body: new FormData(form),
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

            window.location.reload();
        } catch {
            showError(errorBox, 'Lỗi kết nối đến máy chủ.');
        } finally {
            if (submitBtn) submitBtn.disabled = false;
        }
    }

    if (editForm) {
        editForm.addEventListener('submit', function (e) {
            e.preventDefault();
            submitModalForm(editForm, editError, editSubmitBtn);
        });
    }

    if (deleteForm) {
        deleteForm.addEventListener('submit', function (e) {
            e.preventDefault();
            submitModalForm(deleteForm, deleteError, deleteSubmitBtn);
        });
    }

    if (window.HotelCccdQr) {
        const createModalEl = document.getElementById('createKhachHangModal');
        const createFormEl = document.getElementById('createKhachHangForm');
        const createModal = createModalEl ? bs.Modal.getOrCreateInstance(createModalEl) : null;
        if (createFormEl) {
            const createQrOpts = {
                scanBtnEl: document.getElementById('khCreateQrScanBtn'),
                quickInputEl: document.getElementById('khCreateQrQuickInput'),
                hoTenEl: createFormEl.querySelector('[name="CreateForm.HoTen"]'),
                ngaySinhEl: createFormEl.querySelector('[name="CreateForm.NgaySinh"]'),
                gioiTinhEl: createFormEl.querySelector('[name="CreateForm.GioiTinh"]'),
                soGiayToEl: createFormEl.querySelector('[name="CreateForm.SoGiayTo"]'),
                quocTichEl: createFormEl.querySelector('[name="CreateForm.QuocTich"]'),
                diaChiEl: createFormEl.querySelector('[name="CreateForm.DiaChi"]'),
                ghiChuEl: createFormEl.querySelector('[name="CreateForm.GhiChu"]'),
                fileTruocEl: createFormEl.querySelector('[name="CreateForm.FileCccdMatTruoc"]')
            };
            window.HotelCccdQr.bindGuestForm(createQrOpts);

            const toolbarScanBtn = document.getElementById('khToolbarQrScanBtn');
            if (toolbarScanBtn) {
                toolbarScanBtn.addEventListener('click', function () {
                    window.HotelCccdQr.openScanner(function (parsed) {
                        createFormEl.reset();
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
})();

// Phím tắt thao tác nhanh + chọn dòng bằng bàn phím
(function () {
    const bs = window.bootstrap;
    const createModalEl = document.getElementById('createKhachHangModal');
    const createForm = document.getElementById('createKhachHangForm');
    const searchInput = document.querySelector('.kh-search input[name="tuKhoa"]');
    const table = document.querySelector('.kh-table');
    const hasDelete = !!document.getElementById('deleteKhachHangModal');

    function isTyping(el) {
        if (!el) return false;
        const tag = (el.tagName || '').toLowerCase();
        return tag === 'input' || tag === 'textarea' || tag === 'select' || el.isContentEditable === true;
    }

    function modalOpen() {
        return !!document.querySelector('.modal.show');
    }

    function openCreate() {
        if (!createModalEl) return;
        if (bs && bs.Modal) {
            bs.Modal.getOrCreateInstance(createModalEl).show();
        } else {
            createModalEl.classList.add('show', 'd-block');
        }
    }

    if (createModalEl) {
        createModalEl.addEventListener('shown.bs.modal', function () {
            const first = createModalEl.querySelector('input:not([type="hidden"]), textarea, select');
            if (first) first.focus();
        });
    }

    function submitForm(form) {
        if (!form) return;
        if (typeof form.requestSubmit === 'function') {
            form.requestSubmit();
        } else {
            form.submit();
        }
    }

    let rows = [];
    let activeIndex = -1;

    function refreshRows() {
        rows = table
            ? Array.prototype.slice.call(table.querySelectorAll('tbody tr[data-kh-id]'))
            : [];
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

    document.addEventListener('keydown', function (e) {
        const key = e.key;

        // Ctrl/Cmd + Enter: lưu form trong modal đang mở
        if ((e.ctrlKey || e.metaKey) && key === 'Enter') {
            const openModal = document.querySelector('.modal.show');
            if (openModal) {
                e.preventDefault();
                submitForm(openModal.querySelector('form'));
            }
            return;
        }

        if (key === 'F2') {
            e.preventDefault();
            if (!modalOpen()) openCreate();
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

        // Đang đứng trên nút/link: giữ nguyên hành vi mặc định (Enter/Space kích hoạt)
        if (e.target.closest && e.target.closest('button, a') && key !== 'Escape') return;

        refreshRows();

        if (key === 'ArrowDown') {
            e.preventDefault();
            setActive(activeIndex + 1);
            return;
        }

        if (key === 'ArrowUp') {
            e.preventDefault();
            setActive(activeIndex <= 0 ? 0 : activeIndex - 1);
            return;
        }

        if (key === 'Escape') {
            clearActive();
            return;
        }

        if (key === 'Enter') {
            const row = activeRow();
            if (!row) return;
            e.preventDefault();
            const editBtn = row.querySelector('.js-open-edit-khachhang');
            if (editBtn) editBtn.click();
            return;
        }

        if (key === 'Delete' && hasDelete) {
            const row = activeRow();
            if (!row) return;
            e.preventDefault();
            const delBtn = row.querySelector('.js-open-delete-khachhang');
            if (delBtn) delBtn.click();
        }
    });
})();
