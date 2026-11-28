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
            setValue('editSoDienThoai', btn.dataset.sdt);
            setValue('editSoGiayTo', btn.dataset.sogiayto);
            setValue('editGioiTinh', btn.dataset.gioitinh || '1');
            setValue('editQuocTich', btn.dataset.quoctich || 'Việt Nam');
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
})();
