// @ts-nocheck
(function () {
    const filterForm = document.getElementById('dichVuFilterForm');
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

    const editModalEl = document.getElementById('editDichVuModal');
    const editForm = document.getElementById('editDichVuForm');
    const editError = document.getElementById('editDichVuError');
    const editSubmitBtn = document.getElementById('editDichVuSubmitBtn');

    const deleteModalEl = document.getElementById('deleteDichVuModal');
    const deleteForm = document.getElementById('deleteDichVuForm');
    const deleteError = document.getElementById('deleteDichVuError');
    const deleteSubmitBtn = document.getElementById('deleteDichVuSubmitBtn');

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

    document.querySelectorAll('.js-open-edit-dichvu').forEach(function (btn) {
        btn.addEventListener('click', function () {
            hideError(editError);
            setValue('editDichVuId', btn.dataset.id);
            setValue('editTenDichVu', btn.dataset.ten);
            setValue('editNhomDichVu', btn.dataset.nhom || '1');
            setValue('editDonViTinh', btn.dataset.dvt);
            setValue('editDonGia', btn.dataset.dongia);
            setValue('editDichVuTrangThai', btn.dataset.trangthai || '1');
            if (editModal) editModal.show();
        });
    });

    document.querySelectorAll('.js-open-delete-dichvu').forEach(function (btn) {
        btn.addEventListener('click', function () {
            hideError(deleteError);
            setValue('deleteDichVuId', btn.dataset.id);
            setText('deleteDichVuName', btn.dataset.ten);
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
