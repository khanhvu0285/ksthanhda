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
            form.prepend(box);
        }
        return box;
    }

    function init() {
        const filterForm = document.getElementById('dichVuFilterForm');
        if (filterForm) {
            filterForm.querySelectorAll('select').forEach(function (selectEl) {
                selectEl.addEventListener('change', function () {
                    filterForm.requestSubmit();
                });
            });
        }

        const createForm = document.getElementById('createDichVuForm');
        if (createForm) {
            const createError = ensureErrorBox(createForm, 'createDichVuError');
            createForm.addEventListener('submit', async function (e) {
                e.preventDefault();
                hideError(createError);
                if (window.jQuery && typeof window.jQuery(createForm).valid === 'function' && !window.jQuery(createForm).valid()) {
                    return;
                }
                const submitBtn = createForm.querySelector('button[type="submit"]');
                if (submitBtn) submitBtn.disabled = true;
                try {
                    const res = await window.HotelApi.post('/api/dichvu', window.HotelApi.buildFormData(createForm, 'CreateForm'));
                    if (!res.success) {
                        showError(createError, res.message || 'Không thể tạo dịch vụ.');
                        return;
                    }
                    if (window.HotelToast) window.HotelToast.show(res.message || 'Thêm mới dịch vụ thành công.', 'success');
                    await window.HotelApi.syncContent();
                } finally {
                    if (submitBtn) submitBtn.disabled = false;
                }
            });
        }

        const bs = window.bootstrap;
        if (!bs || !bs.Modal) return;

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

        if (editForm) {
            editForm.addEventListener('submit', async function (e) {
                e.preventDefault();
                hideError(editError);
                const id = (document.getElementById('editDichVuId') || {}).value || '';
                if (editSubmitBtn) editSubmitBtn.disabled = true;
                try {
                    const res = await window.HotelApi.put('/api/dichvu/' + encodeURIComponent(id), window.HotelApi.buildFormData(editForm));
                    if (!res.success) {
                        showError(editError, res.message || 'Không thể cập nhật dịch vụ.');
                        return;
                    }
                    if (editModal) editModal.hide();
                    if (window.HotelToast) window.HotelToast.show(res.message || 'Cập nhật dịch vụ thành công.', 'success');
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
                const id = (document.getElementById('deleteDichVuId') || {}).value || '';
                if (deleteSubmitBtn) deleteSubmitBtn.disabled = true;
                try {
                    const res = await window.HotelApi.delete('/api/dichvu/' + encodeURIComponent(id));
                    if (!res.success) {
                        showError(deleteError, res.message || 'Không thể xóa dịch vụ.');
                        return;
                    }
                    if (deleteModal) deleteModal.hide();
                    if (window.HotelToast) window.HotelToast.show(res.message || 'Xóa dịch vụ thành công.', 'success');
                    await window.HotelApi.syncContent();
                } finally {
                    if (deleteSubmitBtn) deleteSubmitBtn.disabled = false;
                }
            });
        }
    }

    init();
    document.addEventListener('hotel:content-synced', init);
})();
